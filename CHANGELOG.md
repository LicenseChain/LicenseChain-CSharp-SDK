# Changelog

# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.0.4] - 2026-12-30

- Added `ActivateDeviceAsync` and `DeactivateDeviceAsync` helpers for `POST /v1/licenses/activate` and `POST /v1/licenses/deactivate`.

## [1.0.3] - 2026-10-20

- Fixed webhook signature verification to use constant-time comparison.

## [1.0.2] - 2026-10-11

- Updated .NET badge and install snippets to net10.0 / LicenseChain.CSharp.SDK.
- Set PackageProjectUrl to https://licensechain.app and copyright to LicenseChain LLC.

## [1.0.1] - 2026-10-10

- Relicensed public surface under Elastic License 2.0 (ELv2).
- Retargeted library and samples from `net6.0` to `net10.0`; CI matrix covers .NET 8 and 10.
- Added Dependabot for NuGet and GitHub Actions.

## [1.0.0] - 2026-04-06

- Initial public SDK surface with repository documentation kit.
