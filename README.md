# Ship Code, Switch Features

Deployment ships code; flags control features. Keep them apart, and you can ship small before
a feature is ready, and switch it off in seconds when it goes wrong. This talk follows one API
endpoint from unfinished to released to under attack. A **release flag** hides it while it's
being built in small deploys. A **kill switch** turns it off on a Saturday night, without a
deploy or a developer. Then it covers what makes flags safe: permissions and history, one
meaning per flag, a tested "off" path, and a removal date. It also covers when a flag isn't
worth it.

**Read the article:** [English](https://rodrigofnascimento.github.io/ship-code-switch-features/en/) · [Português (BR)](https://rodrigofnascimento.github.io/ship-code-switch-features/pt-br/)<br>
**Slides (pt-BR):** [rodrigofnascimento.github.io/ship-code-switch-features/slides](https://rodrigofnascimento.github.io/ship-code-switch-features/slides/)

## Examples

| Example | What it shows | Run |
|---|---|---|
| [01-hand-rolled-flag](examples/01-hand-rolled-flag) | A release flag and a kill switch on one endpoint, checked in one place | `dotnet test examples/01-hand-rolled-flag/tests/HandRolledFlag.Tests` |
| [02-feature-management](examples/02-feature-management) | The same flag with Microsoft.FeatureManagement, switched while the app runs | `dotnet test examples/02-feature-management/tests/LibraryFlag.Tests` |
| [03-flag-expiry](examples/03-flag-expiry) | A test that fails the build when a release flag outlives its removal date | `dotnet test examples/03-flag-expiry/tests/FlagExpiry.Tests` |

Each example's README is a tutorial you can follow without opening the code. Start with 01.

Run everything:

```bash
dotnet test examples/Examples.slnx
```

Requires the [.NET SDK](https://dotnet.microsoft.com/download) 10 or later.

## Repository layout

```
examples/   working .NET code shown in the talk, with tests
slides/     Slidev deck (pt-BR). From the repo root: `npm install`, then `npm run slides`
article/    the article (EN + pt-BR). From the repo root: `npm run article`
```

## References
- U.S. Securities and Exchange Commission, [In the Matter of Knight Capital Americas LLC](https://www.sec.gov/litigation/admin/2013/34-70694.pdf) (Release No. 34-70694, 2013): how a reused flag and forgotten code cost more than $460 million in about 45 minutes
- Microsoft, [.NET feature management](https://learn.microsoft.com/en-us/azure/azure-app-configuration/feature-management-dotnet-reference): the library used in example 02
- Pete Hodgson, [Feature Toggles (aka Feature Flags)](https://martinfowler.com/articles/feature-toggles.html): the kinds of flags and how long each should live

## License

- **Code** (`examples/`, build scripts): [MIT](LICENSE).
- **Article and slides** (`article/`, `slides/`): [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/).
  You can share and adapt them if you credit the author.

---

Made by [Rodrigo Nascimento](https://github.com/RodrigoFNascimento).
