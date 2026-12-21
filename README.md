# Ship Code, Switch Features

<!-- One-paragraph summary: the talk's takeaway, written for someone who never saw it. -->

**Read the article:** [English](https://rodrigofnascimento.github.io/ship-code-switch-features/en/) · [Português (BR)](https://rodrigofnascimento.github.io/ship-code-switch-features/pt-br/)
**Slides (pt-BR):** [rodrigofnascimento.github.io/ship-code-switch-features/slides](https://rodrigofnascimento.github.io/ship-code-switch-features/slides/)

## Examples

| Example | What it shows | Run |
|---|---|---|
| [01-hand-rolled-flag](examples/01-hand-rolled-flag) | A release flag and a kill switch on one endpoint, checked in one place | `dotnet test examples/01-hand-rolled-flag/tests/HandRolledFlag.Tests` |
| [02-feature-management](examples/02-feature-management) | The same flag with Microsoft.FeatureManagement, switched while the app runs | `dotnet test examples/02-feature-management/tests/LibraryFlag.Tests` |
| [03-flag-expiry](examples/03-flag-expiry) | A test that fails the build when a release flag outlives its removal date | `dotnet test examples/03-flag-expiry/tests/FlagExpiry.Tests` |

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
<!-- - [Title](url): why it's worth reading -->

## License

- **Code** (`examples/`, build scripts): [MIT](LICENSE).
- **Article and slides** (`article/`, `slides/`): [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/).
  You can share and adapt them if you credit the author.

---

Made by [Rodrigo Nascimento](https://github.com/RodrigoFNascimento).
