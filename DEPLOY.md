# Як викласти портфоліо в інтернет (GitHub Pages)

Проєкт зібрано на **Blazor WebAssembly (.NET 10)** — після публікації це чистий статичний сайт (**безкоштовно, без cold start, з HTTPS**).

## Деплой через GitHub Pages (основний спосіб)

Workflow [deploy.yml](.github/workflows/deploy.yml) уже готовий і автоматично збирає .NET 10 Blazor WASM при кожному `git push` у гілку `main`.

### Варіант А — коротке посилання `https://dreamtroperx.github.io/`
1. У репозиторії `DreamTroperX/DreamTroperX.github.io` (або в новому репозиторії `DreamTroperX/portfolio`):
   ```bash
   cd E:\портфоліо
   git remote add origin https://github.com/DreamTroperX/DreamTroperX.github.io.git
   git push -u origin main
   ```
   *(Якщо в `DreamTroperX.github.io` залишився старий шаблон із 2024 року — можна зробити `git push -u origin main --force` або використати окремий репозиторій `DreamTroperX/portfolio`, щоб отримати адресу `https://dreamtroperx.github.io/portfolio/`).*
2. Відкрий **GitHub → репозиторій → Settings → Pages**.
3. У **Build and deployment → Source** вибери **GitHub Actions**.
4. Відкрий вкладку **Actions** — через 1–2 хвилини сайт збереться і стане доступним онлайн.

## Альтернатива — Cloudflare Pages
- **Build command:** `dotnet publish Portfolio.Web/Portfolio.Web.csproj -c Release -o release`
- **Build output directory:** `release/wwwroot`
*(GitHub Pages зручніший, бо в `.github/workflows/deploy.yml` вже явно встановлено `.NET 10 SDK`.)*
