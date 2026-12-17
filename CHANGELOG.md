# Changelog
All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [5.13.0] - 2026-12-17
### Added
- Send form task comments with `SendToHeadHunterChannel()` and read `ChannelType.HeadHunter` in task comments.

## [5.12.0] - 2026-12-07
### Added
- Pin and unpin task comments and private notes in single and batch requests, including through the `WithPin` builder method.
- Read pin events and current pin state in comments returned by single and batch requests.

### Fixed
- Use the correct URL for batch comment requests and omit `previous_note_id` when it is zero.

## [5.11.0] - 2026-12-04
### Added
- `SourceType.PayChex_Employees` (`paychex_employees`).

### Fixed
- `GetCatalog` and `GetCatalogs` no longer fail when `source_type` is a value unknown to the client; it is read as `SourceType.Default`.

## [5.10.0] - 2026-11-23
### Added
- Added support for AwaitingNodeApproval BPMN nodes and token events, including the awaited node ID and waiting duration.

## [5.9.0] - 2026-11-13
### Added
- Add supervisors when creating or updating a bot with the request builders.
- Remove supervisors when updating a bot with the request builder.
- Bot responses expose supervisor IDs through the Supervisors property.

## [5.8.0] - 2026-11-10
### Added
- Added support for the public Chats API.

## [5.7.1] - 2026-10-30
### Changed
- `DownloadFile(File)` downloads link attachments by `Url` without the access token instead of returning `ErrorCode.FileIsMissing`, as before 5.7.0 but without the token. The response may be a web page, not the file.
- `DownloadFile(File)` with `Id` uses `File.Url` when its host is the `Origin`/`FilesOrigin` host, which restores self-hosted installations under a path prefix.

## [5.7.0] - 2026-10-28
### Breaking
- `DownloadFile(File)` does not download link attachments (no size and MD5) and returns `ErrorCode.FileIsMissing`; `EnsureSuccess()` on such a file now throws.
- `UploadFile` with the static `PyrusClient.Settings` where only `Origin` or only `FilesOrigin` is changed: uploads go to `{Origin}/files/upload` instead of `FilesOrigin`.

### Changed
- `DownloadFile(File)` with `Id` downloads from an address built from `Origin`/`FilesOrigin`; `File.Url` is ignored.
- `DownloadFile(File)` without `Id` sends the access token only if the scheme matches and the host is the `Origin`/`FilesOrigin` host or its parent domain (e.g. `pyrus.com`).
- Self-hosted with only `Origin` set: files are downloaded from `/services/attachment` on the `Origin` host.
- `UploadFile` and `DownloadFile(File)` choose between `Origin` and `FilesOrigin` by comparing them with the Pyrus defaults, not with the static `PyrusClient.Settings`.
- An invalid `Origin` in `DownloadFile(File)` is reported as `PyrusApiClientException`.

## [2.1.14] - 2019-06-11
### Added
- This CHANGELOG file.
- added new error codes.
- schedule task to utc date with time.
- return decimal_places for form field number
- return task current step

### Changed
- Fixed closing file stream on retry
