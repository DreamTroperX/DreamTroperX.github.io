using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Portfolio.Web.Services;

public sealed class AnalyzedClassResult
{
    public string ClassName { get; init; } = string.Empty;
    public int LOC { get; init; }
    public int MethodCount { get; init; }
    public int WMC { get; init; }
    public int RFC { get; init; }
    public int CBO { get; init; }
    public int LCOM { get; init; }
    public double HalsteadVolume { get; init; }
    public double ComplexityIndex { get; init; }
    public string Tier { get; init; } = "Low";
}

public sealed class AnalysisReport
{
    public List<AnalyzedClassResult> Classes { get; init; } = [];
    public int TotalLOC { get; init; }
    public double AvgWMC { get; init; }
    public double AvgRFC { get; init; }
    public double AvgCBO { get; init; }
    public double AvgLCOM { get; init; }
    public double AvgHalstead { get; init; }
    public double OverallScore { get; init; }
    public string OverallTier { get; init; } = "Low";
    public int SyntaxErrorCount { get; init; }
    public double ElapsedMs { get; init; }
    public List<(string Uk, string En)> Diagnostics { get; init; } = [];
}

public sealed record CodeSample(string Id, string TitleUk, string TitleEn, string ExpectedTier, string Code);

/// <summary>
/// Client-side Roslyn AST & Chidamber-Kemerer metrics engine adapted from ArchitectureAnalyzer.Core.
/// Runs 100% in the browser via Blazor WebAssembly.
/// </summary>
public static class RoslynAnalyzerEngine
{
    public static AnalysisReport Analyze(string sourceCode)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();

        if (string.IsNullOrWhiteSpace(sourceCode))
        {
            sw.Stop();
            return new AnalysisReport { ElapsedMs = sw.Elapsed.TotalMilliseconds };
        }

        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetRoot();
        var syntaxErrors = tree.GetDiagnostics().Count(d => d.Severity == DiagnosticSeverity.Error);

        int logicalLines = CountLogicalLines(sourceCode);
        var classes = root.DescendantNodes().OfType<ClassDeclarationSyntax>().ToList();
        var results = new List<AnalyzedClassResult>();

        foreach (var cls in classes)
        {
            var spanLines = cls.GetLocation().GetLineSpan();
            int classLoc = Math.Max(1, spanLines.EndLinePosition.Line - spanLines.StartLinePosition.Line + 1);
            results.Add(ExtractClassMetrics(cls, classLoc));
        }

        double avgWmc = results.Count > 0 ? results.Average(c => c.WMC) : 0;
        double avgRfc = results.Count > 0 ? results.Average(c => c.RFC) : 0;
        double avgCbo = results.Count > 0 ? results.Average(c => c.CBO) : 0;
        double avgLcom = results.Count > 0 ? results.Average(c => c.LCOM) : 0;
        double avgHalstead = results.Count > 0 ? results.Average(c => c.HalsteadVolume) : 0;
        double overallScore = results.Count > 0 ? results.Average(c => c.ComplexityIndex) : 0;

        string overallTier = ClassifyTier(overallScore);
        var diagnostics = BuildDiagnostics(results, syntaxErrors);

        sw.Stop();

        return new AnalysisReport
        {
            Classes = results,
            TotalLOC = logicalLines,
            AvgWMC = Math.Round(avgWmc, 2),
            AvgRFC = Math.Round(avgRfc, 2),
            AvgCBO = Math.Round(avgCbo, 2),
            AvgLCOM = Math.Round(avgLcom, 2),
            AvgHalstead = Math.Round(avgHalstead, 1),
            OverallScore = Math.Round(overallScore, 1),
            OverallTier = overallTier,
            SyntaxErrorCount = syntaxErrors,
            ElapsedMs = Math.Round(sw.Elapsed.TotalMilliseconds, 1),
            Diagnostics = diagnostics
        };
    }

    private static int CountLogicalLines(string code) =>
        code.Split('\n').Count(line => !string.IsNullOrWhiteSpace(line) && !line.TrimStart().StartsWith("//"));

    private static AnalyzedClassResult ExtractClassMetrics(ClassDeclarationSyntax cls, int loc)
    {
        var methods = cls.DescendantNodes().OfType<MethodDeclarationSyntax>().ToList();

        int wmc = methods.Sum(CalculateCyclomaticComplexity);
        if (wmc <= 0) wmc = 1;

        int invocations = cls.DescendantNodes().OfType<InvocationExpressionSyntax>().Count();
        int rfc = Math.Max(1, methods.Count + invocations);

        int cbo = CalculateCbo(cls);
        int lcom = CalculateLcom(cls, methods);
        double halstead = CalculateHalsteadVolume(cls);

        // Log-normalized composite architectural complexity score (0..100)
        double normWmc = Math.Min(1.0, Math.Log2(wmc + 1) / Math.Log2(36));
        double normRfc = Math.Min(1.0, Math.Log2(rfc + 1) / Math.Log2(45));
        double normCbo = Math.Min(1.0, cbo / 10.0);
        double normLcom = Math.Min(1.0, Math.Max(0, lcom - 1) / 4.0);
        double normHalstead = Math.Min(1.0, Math.Log10(halstead + 1) / 3.4);

        double score = (normWmc * 0.32 + normRfc * 0.22 + normCbo * 0.18 + normLcom * 0.14 + normHalstead * 0.14) * 100.0;
        score = Math.Clamp(Math.Round(score, 1), 0, 100);

        return new AnalyzedClassResult
        {
            ClassName = cls.Identifier.Text,
            LOC = loc,
            MethodCount = methods.Count,
            WMC = wmc,
            RFC = rfc,
            CBO = cbo,
            LCOM = lcom,
            HalsteadVolume = Math.Round(halstead, 1),
            ComplexityIndex = score,
            Tier = ClassifyTier(score)
        };
    }

    private static string ClassifyTier(double score) => score switch
    {
        < 35 => "Low",
        < 65 => "Moderate",
        _ => "High"
    };

    private static int CalculateCbo(ClassDeclarationSyntax cls)
    {
        var coupledTypes = new HashSet<string>();
        foreach (var fld in cls.DescendantNodes().OfType<FieldDeclarationSyntax>())
            coupledTypes.Add(fld.Declaration.Type.ToString());
        foreach (var prop in cls.DescendantNodes().OfType<PropertyDeclarationSyntax>())
            coupledTypes.Add(prop.Type.ToString());
        return coupledTypes.Count;
    }

    private static double CalculateHalsteadVolume(ClassDeclarationSyntax cls)
    {
        var tokens = cls.DescendantTokens()
            .Where(t => t.IsKind(SyntaxKind.IdentifierToken) || t.IsKind(SyntaxKind.NumericLiteralToken))
            .ToList();

        double totalTokens = tokens.Count;
        double uniqueTokens = tokens.Select(t => t.Text).Distinct().Count();
        return (uniqueTokens > 1 && totalTokens > 0) ? totalTokens * Math.Log2(uniqueTokens) : 10.0;
    }

    private static int CalculateLcom(ClassDeclarationSyntax cls, List<MethodDeclarationSyntax> methods)
    {
        if (methods.Count == 0) return 1;

        var stateMembers = cls.DescendantNodes()
            .OfType<FieldDeclarationSyntax>()
            .SelectMany(f => f.Declaration.Variables.Select(v => v.Identifier.Text))
            .ToHashSet();

        foreach (var prop in cls.DescendantNodes().OfType<PropertyDeclarationSyntax>())
            stateMembers.Add(prop.Identifier.Text);

        if (stateMembers.Count == 0) return 1;

        var methodUses = methods
            .Select(m => m.DescendantNodes()
                .OfType<IdentifierNameSyntax>()
                .Select(id => id.Identifier.Text)
                .Where(stateMembers.Contains)
                .ToHashSet())
            .ToList();

        int disjointSets = CountConnectedComponents(methodUses);
        return disjointSets > 1 ? disjointSets + 1 : 1;
    }

    private static int CountConnectedComponents(List<HashSet<string>> methodUses)
    {
        int n = methodUses.Count;
        int components = 0;
        bool[] visited = new bool[n];

        for (int i = 0; i < n; i++)
        {
            if (visited[i]) continue;
            components++;
            var queue = new Queue<int>();
            queue.Enqueue(i);
            visited[i] = true;

            while (queue.Count > 0)
            {
                int curr = queue.Dequeue();
                for (int j = 0; j < n; j++)
                {
                    if (!visited[j] && methodUses[curr].Overlaps(methodUses[j]))
                    {
                        visited[j] = true;
                        queue.Enqueue(j);
                    }
                }
            }
        }

        return components;
    }

    private static int CalculateCyclomaticComplexity(MethodDeclarationSyntax method)
    {
        SyntaxNode? body = method.Body ?? (SyntaxNode?)method.ExpressionBody;
        if (body == null) return 1;

        return 1 + body.DescendantNodes().Count(node =>
            node is IfStatementSyntax
            || node is WhileStatementSyntax
            || node is ForStatementSyntax
            || node is ForEachStatementSyntax
            || node is CaseSwitchLabelSyntax
            || node is CatchClauseSyntax
            || node.IsKind(SyntaxKind.ConditionalExpression)
            || node.IsKind(SyntaxKind.LogicalAndExpression)
            || node.IsKind(SyntaxKind.LogicalOrExpression));
    }

    private static List<(string Uk, string En)> BuildDiagnostics(List<AnalyzedClassResult> classes, int syntaxErrors)
    {
        var list = new List<(string Uk, string En)>();

        if (syntaxErrors > 0)
        {
            list.Add((
                $"Знайдено {syntaxErrors} синтаксичних попереджень/помилок — Roslyn відновив AST частково.",
                $"Detected {syntaxErrors} syntax issue(s) — Roslyn recovered a partial AST."
            ));
        }

        if (classes.Count == 0)
        {
            list.Add((
                "Класів (class) не знайдено. Додайте оголошення класу C# для обчислення CK-метрик.",
                "No C# class declarations found. Add a class declaration to compute CK metrics."
            ));
            return list;
        }

        foreach (var c in classes)
        {
            if (c.WMC >= 15)
                list.Add((
                    $"{c.ClassName}: висока цикломатична складність (WMC = {c.WMC}). Рекомендовано декомпозицію розгалужень.",
                    $"{c.ClassName}: high cyclomatic complexity (WMC = {c.WMC}). Consider decomposing branching logic."
                ));
            if (c.LCOM >= 3)
                list.Add((
                    $"{c.ClassName}: низька зв'язність (LCOM = {c.LCOM}). Порушення Single Responsibility — варто розділити клас.",
                    $"{c.ClassName}: low cohesion (LCOM = {c.LCOM}). Potential SRP violation — consider splitting responsibilities."
                ));
            if (c.CBO >= 6)
                list.Add((
                    $"{c.ClassName}: високе зчеплення (CBO = {c.CBO}). Забагато залежностей у полях/властивостях.",
                    $"{c.ClassName}: high coupling (CBO = {c.CBO}). Too many field/property type dependencies."
                ));
        }

        if (list.Count == 0)
        {
            list.Add((
                "Архітектура збалансована: усі метрики Chidamber & Kemerer знаходяться в межах норми.",
                "Balanced architecture: all Chidamber & Kemerer metrics fall within healthy thresholds."
            ));
        }

        return list;
    }

    public static readonly List<CodeSample> Samples =
    [
        new(
            Id: "clean",
            TitleUk: "Чистий доменний сервіс",
            TitleEn: "Clean Domain Service",
            ExpectedTier: "Low",
            Code: """
namespace Banking.Domain;

public sealed class InterestCalculator
{
    private readonly decimal _annualRate;

    public InterestCalculator(decimal annualRate)
    {
        _annualRate = annualRate;
    }

    public decimal CalculateMonthly(decimal balance)
    {
        if (balance <= 0)
            return 0m;

        return Math.Round(balance * (_annualRate / 12m), 2);
    }

    public decimal ProjectYearly(decimal balance)
    {
        return balance + CalculateMonthly(balance) * 12m;
    }
}
"""
        ),
        new(
            Id: "moderate",
            TitleUk: "Помірний сервіс бронювання",
            TitleEn: "Moderate Booking Service",
            ExpectedTier: "Moderate",
            Code: """
namespace LakePark.Services;

public class BookingService
{
    private readonly IBookingRepository _bookings;
    private readonly IRoomRepository _rooms;
    private readonly INotificationClient _notifier;
    private readonly IClock _clock;

    public BookingService(IBookingRepository bookings, IRoomRepository rooms, INotificationClient notifier, IClock clock)
    {
        _bookings = bookings;
        _rooms = rooms;
        _notifier = notifier;
        _clock = clock;
    }

    public bool TryCreateBooking(int roomId, DateTime from, DateTime to, string guestEmail)
    {
        if (from >= to || from < _clock.UtcNow)
            return false;

        var room = _rooms.FindById(roomId);
        if (room == null || !room.IsActive)
            return false;

        var existing = _bookings.GetForRoom(roomId);
        foreach (var item in existing)
        {
            if (from < item.EndDate && to > item.StartDate)
                return false;
        }

        var nights = (to - from).Days;
        var total = nights > 7 ? room.NightlyRate * nights * 0.9m : room.NightlyRate * nights;
        _bookings.Save(roomId, from, to, total);
        _notifier.SendConfirmation(guestEmail, total);
        return true;
    }
}
"""
        ),
        new(
            Id: "complex",
            TitleUk: "Перевантажений God Class",
            TitleEn: "Overloaded God Class",
            ExpectedTier: "High",
            Code: """
namespace Legacy.Monolith;

public class OrderProcessingManager
{
    private readonly SqlConnection _db;
    private readonly SmtpClient _smtp;
    private readonly HttpClient _http;
    private readonly MemoryCache _cache;
    private readonly FileLogger _logger;
    private readonly PaymentGateway _payments;
    private readonly TaxService _tax;
    private readonly DiscountEngine _discounts;
    public string CurrentRegion { get; set; } = "UA";
    public bool MaintenanceMode { get; set; }

    public string ProcessOrder(int userId, List<decimal> prices, string coupon, string paymentType, bool isVip)
    {
        if (MaintenanceMode) return "MAINTENANCE";
        if (userId <= 0 || prices == null || prices.Count == 0) return "INVALID";

        decimal subtotal = 0;
        for (int i = 0; i < prices.Count; i++)
        {
            if (prices[i] > 0)
                subtotal += prices[i];
            else
                _logger.Warn("Negative price");
        }

        if (!string.IsNullOrEmpty(coupon))
        {
            if (coupon == "VIP50" && isVip) subtotal *= 0.5m;
            else if (coupon == "WELCOME10" || coupon == "PROMO") subtotal *= 0.9m;
            else if (coupon.StartsWith("CORP") && subtotal > 1000) subtotal -= 150m;
        }

        var tax = CurrentRegion == "UA" ? _tax.CalculateUa(subtotal) : _tax.CalculateEu(subtotal);
        var total = subtotal + tax;

        try
        {
            if (paymentType == "CARD") _payments.ChargeCard(userId, total);
            else if (paymentType == "APPLE_PAY" || paymentType == "GOOGLE_PAY") _payments.ChargeWallet(userId, total);
            else return "UNSUPPORTED_PAYMENT";
        }
        catch (Exception ex)
        {
            _logger.Error(ex.Message);
            return "FAILED";
        }

        _db.Execute("INSERT INTO Orders ...");
        _cache.Remove($"user_{userId}");
        _smtp.Send("noreply@shop.local", "Order confirmed");
        _http.PostAsync("https://analytics.internal/event", null);
        return "OK";
    }

    public void ExportMonthlyAuditCsv(string path)
    {
        _logger.Info($"Exporting to {path}");
        _db.Execute("SELECT * FROM AuditLog");
    }

    public void WarmupCache()
    {
        _cache.Set("regions", CurrentRegion);
    }
}
"""
        )
    ];
}
