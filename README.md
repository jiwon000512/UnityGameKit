# GameKit

모바일 게임 공통 기반 UPM 패키지 (`com.jiwon.gamekit`). Unity 6, Newtonsoft.Json 의존.

## 설치

`Packages/manifest.json`:

```json
"com.jiwon.gamekit": "https://github.com/jiwon000512/UnityGameKit.git"
```

개발 중 로컬 참조: `"com.jiwon.gamekit": "file:../../../UnityGameKit"` (Packages 폴더 기준 상대 경로).

## 모듈

| 어셈블리 | 클래스 | 용도 |
|---|---|---|
| GameKit.Unity | `MonoSingleton<T>` | Manager 베이스. 없으면 생성, 중복 파괴, 씬 유지 |
| GameKit.Core | `EventBus` | 순수 C# 사건 버스. 타입 키 발행·구독, `Subscribe<T>`가 돌려준 `IDisposable`로 해제, 스냅샷 순회. Core 계층이 생성자로 받아 쓴다 |
| GameKit.Unity | `EventManager` | `EventBus` 파사드(`Bus`). Game 계층이 `Bus`를 꺼내 Core에 넘긴다 |
| GameKit.Unity | `PoolManager`, `PooledObject` | 프리팹 풀. `Get(prefab, parent)` / `Release(instance)` |
| GameKit.Core | `Table`, `Table<TId>` | 테이블 행 공통 부모. Id는 `string` 또는 `int` |
| GameKit.Core | `TableSet` | 행 묶음. 클래스 이름 = 파일 이름(`XXTable` → `XXTable.json`), 처음 부를 때 읽기. `GetAll<T>()`(파일 순서)·`Get<T>(id)`. 문자열 칸은 enum으로 |
| GameKit.Unity | `TableManager` | `Resources/Data/`에서 읽는 `TableSet`(`Tables`)을 들고 `GetAll`·`Get`을 넘긴다 |
| GameKit.Core | `TableFile<TRow>` | 테이블 봉투 `{ table, version, notes, rows }`. `table`은 클래스 이름과 같아야 한다 |
| GameKit.Unity | `DataManager` | `persistentDataPath/{key}.json` 저장·로드·삭제. 원자적 교체 |
| GameKit.Core | `SaveFile<T>` | 세이브 봉투 `{ Version, SavedAtUtc, Data }` |
| GameKit.Unity | `UIManager`, `UIView` | `Resources/UI/{TypeName}` 프리팹을 열고 닫는 스택. 루트 캔버스 자동 생성 |

## 사용

```csharp
BreadTable toast = TableManager.Instance.Get<BreadTable>("b01");        // Resources/Data/BreadTable.json
IReadOnlyList<BreadTable> breads = TableManager.Instance.GetAll<BreadTable>();

DataManager.Instance.Save("zoo", saveData, version: 1);
if (DataManager.Instance.TryLoad("zoo", out SaveFile<SaveData> file)) { /* file.Data, file.SavedAtUtc */ }

EventBus bus = EventManager.Instance.Bus;                                // Core에는 이 인스턴스를 생성자로
IDisposable token = bus.Subscribe<CoinsChanged>(Wallet_CoinsChanged);
bus.Publish(new CoinsChanged(120));
token.Dispose();

GameObject visitor = PoolManager.Instance.Get(visitorPrefab, parent);
PoolManager.Instance.Release(visitor);

GachaPopupView popup = UIManager.Instance.Open<GachaPopupView>(args);
UIManager.Instance.Close(popup);
```

## 규약

코드 규칙·프로그래밍 규약은 동물원 타이쿤 저장소(jiwon000512/IdleTycoon)의 `기획/코드-규칙.md`, `기획/프로그래밍-규약.md`를 따른다. 주석·로그 최소화, 핵심 기능만.
