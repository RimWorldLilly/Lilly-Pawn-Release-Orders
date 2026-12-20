# AI Work Guide — Lilly Pawn Release Orders

## 작업 시작 전

1. 이 문서를 읽는다.
2. 공통 규칙 원본인 [RimWorldModBase README.MD](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)를 읽는다.
3. 대상 게임은 RimWorld 1.7로 고정한다. 다른 게임 버전의 API를 임의로 섞지 않는다.

## 프로젝트 정보

- 표시 이름: Lilly Pawn Release Orders
- 저장소 예정 이름: `RimWorldLilly/Lilly-Pawn-Release-Orders`
- PackageId: `lilly.pawnreleaseorders`
- Harmony ID: `lilly.pawnreleaseorders`
- Assembly: `LillyPawnReleaseOrders.dll`
- Namespace: `Lilly.PawnReleaseOrders`
- 프로젝트: `Source/PawnReleaseOrders.csproj`
- 빌드 스크립트: 루트 `Build.bat`
- 출력: `Assemblies/LillyPawnReleaseOrders.dll`
- 지원 게임: RimWorld 1.7

## 핵심 구현

- `Source/Patches/Patch_ThingOwner_TryDropPawn.cs`
  - `ThingOwner.TryDrop`의 맵 좌표를 받는 배출 오버로드를 패치한다.
  - `ThingOwner.TryDropAll`도 개별 `TryDrop`을 호출하므로 관/동면관 등의 일괄 배출을 함께 감지한다.
  - `ThingOwnerUtility.SpawnedParentOrMe(owner.Owner)`가 반환하는 상위 Thing이 `Building`인 경우만 처리한다.
  - 성공적으로 같은 맵에 배출된 Pawn만 후속 작업에 전달한다.
  - 폰 생성·소환·Pawn 인벤토리·캐러밴 등은 대상으로 삼지 않는다.
- `Source/ReleasedPawnOrderUtility.cs`
  - 적대 Pawn은 바닐라 `CanBeArrestedBy`와 `CaptureUtility.TryGetBed`를 검사하고 `JobDefOf.Arrest`를 대기열에 추가한다.
  - 비적대 다운 Pawn은 바닐라 수동 구조 조건, `HealthAIUtility.CanRescueNow`, `RestUtility.FindBedFor`를 검사하고 `JobDefOf.Rescue`를 대기열에 추가한다.
  - 자유 정착민 중 조작 능력이 있고 다운되지 않은 Pawn만 작업자로 사용한다.
  - 현재 작업 및 기존 대기열의 Rescue/Arrest 수가 적은 정착민부터 선택해 작업을 분산한다.
  - `TryTakeOrderedJob(..., requestQueueing: true)`는 현재 작업이 idle이고 대기열이 이미 있으면 내부에서 기존 대기열을 지운다. 따라서 대기열이 비어 있을 때만 이 API를 사용하고, 기존 대기 작업이 있으면 `Job.TryMakePreToilReservations` 성공 후 `JobQueue.EnqueueLast`로 추가한다.
  - 중복 확인은 현재 작업뿐 아니라 `Pawn_JobTracker.jobQueue`의 대기 작업도 검사한다.
- `Source/Mod.cs`
  - 두 기능의 독립적인 Mod Settings 토글을 관리한다.

## 설계상 주의사항

- `ThingOwner.TryDrop` 패치에서 모든 Pawn 생성 이벤트를 감지하도록 확대하지 않는다. 건물의 보관소에서 실제 배출된 Pawn에 한정한다.
- 구조·구속은 Pawn에게 강제 Job을 직접 넣는 방식이 아니라, 정착민의 작업 대기열에 바닐라 Job을 예약하는 방식으로 유지한다.
- 적대 Pawn은 구조하지 않는다. 비적대 Pawn은 구속하지 않는다.
- 바닐라 침상·체포·구조 조건이 만족되지 않으면 자동으로 우회하거나 즉시 강제 배정하지 않는다.
- 새로 지원할 컨테이너 유형이 Building이 아닌 별도 holder라면, 실제 parent-holder 체인과 배출 경로를 확인하고 범위를 명시적으로 확장한다.
- 기능 수정 시 About 설명, README, 이 문서, 한국어/영어 번역 및 CHANGELOG를 함께 갱신한다.

## 현재 검증 상태

- 프로젝트 및 기본 파일 구조 생성.
- RimWorldModBase 기준의 Build.bat / net10.0 프로젝트 참조 설정 추가.
- Bulk Actions의 기존 Rescue/Arrest 조건과 작업 예약 패턴을 기준으로 구현.
- 게임 설치 DLL이 없는 환경에서는 실제 `dotnet build`를 검증할 수 없으므로, 로컬 RimWorld 1.7 설치에서 Build.bat 실행 후 빌드 및 게임 내 테스트가 필요하다.
