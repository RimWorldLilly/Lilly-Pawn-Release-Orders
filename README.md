# Lilly Pawn Release Orders

RimWorld 1.7용 독립 모드입니다. 동면관 등 폰을 내부에 보관하는 **건물의 ThingOwner에서 폰이 맵으로 배출되는 순간**을 감지해 바닐라 구조 또는 구속 작업을 자동 예약합니다.

## 기능

| 상황 | 자동 처리 |
|---|---|
| 비적대 세력의 다운 폰 | 바닐라 수동 구조 가능 조건 및 구조 침상을 확인한 뒤 `Rescue` 작업 예약 |
| 적대 세력 폰 | 바닐라 체포 조건 및 죄수 침상을 확인한 뒤 `Arrest` 작업 예약 |
| 바닐라 조건 불충족 | 아무 작업도 예약하지 않음 |

현재 진행 중인 정착민 작업을 강제로 중단하지 않고 작업 대기열에 추가합니다. 연속해서 여러 폰이 배출될 때 앞선 명령이 덮어써지지 않도록 기존 대기열이 있으면 예약을 확인한 뒤 `JobQueue.EnqueueLast`로 뒤에 추가합니다. 현재 작업과 대기 중인 구조·구속 작업 수가 적은 정착민부터 선택합니다. 작업 가능한 자유 정착민이 없거나 적절한 침상이 없으면 해당 대상은 건너뜁니다.

## 감지 범위

Harmony 패치는 `ThingOwner.TryDrop`의 실제 배출 오버로드를 감지합니다. `ThingOwner.TryDropAll`도 내부에서 이 메서드를 호출하므로, 동면관처럼 열기 또는 해체 시 내부 Pawn을 배출하는 건물도 포함됩니다.

폰의 일반 생성·소환, 폰 인벤토리, 캐러밴 등 건물이 아닌 보관소에서의 이동은 감지하지 않습니다. 건물의 ThingOwner에서 성공적으로 배출되어 같은 맵에 생성된 Pawn만 처리합니다.

## 설정

옵션 > 모드 설정 > **Automatic Pawn Rescue and Arrest**에서 각각 설정할 수 있습니다.

- 비적대 다운 폰 자동 구조 (기본 켜짐)
- 적대 폰 자동 구속 (기본 켜짐)

## 요구 사항 및 빌드

- RimWorld 1.7
- Harmony 3.0
- .NET SDK 10 또는 11

모드 루트의 `Build.bat`을 실행합니다. `Source/PawnReleaseOrders.csproj`가 `Assemblies/LillyPawnReleaseOrders.dll`을 생성합니다. 게임 및 Harmony 참조는 RimWorldModBase 템플릿에 맞춰 상대경로로 계산하며 드라이브 문자를 하드코딩하지 않습니다.

## 프로젝트 규칙

공통 빌드·경로·버전·문서 규칙은 [RimWorldModBase README.MD](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)를 따릅니다. 저장소에 변경 사항을 커밋할 때마다 `CHANGELOG.txt`를 같은 커밋에서 갱신하고, `About.xml`의 PATCH 버전은 기본 브랜치의 누적 커밋 수와 일치시킵니다.

GitHub source: https://github.com/RimWorldLilly/Lilly-Pawn-Release-Orders
