# Documentation maintenance

## Keeping docs current

Update the following together when behaviour changes:

| Change | Docs to update |
|--------|----------------|
| New endpoint | `docs/api-reference/INDEX.md`, controller page, `docs/flows/`, root `README.md` endpoint table, `ARCHITECTURE.md` interfaces |
| New config key | `docs/configuration.md`, root `README.md` configuration section |
| New service method | `docs/components/application-services.md`, unit tests |
| New invariant | `docs/invariants.md`, architecture tests if mechanically checkable |
| Rename | Archive references, `docs/INDEX.md`, root docs |

## Root-document parity

The root documents (`README.md`, `ARCHITECTURE.md`, `CONTRIBUTING.md`, `CODE_OF_CONDUCT.md`, `SECURITY.md`, `PRIVACY.md`, `ROADMAP.md`) use the `github-md-template-fidelity` templates. Changes there must follow the template rules; `docs/` should then be updated to complement them without duplicating their prose.

## Ownership

Repository owner: hmlendea.
