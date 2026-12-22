# 0.6.14

선택 삭제 시 연결된 도로 부속 요소나 선택 밖의 관련 오브젝트가 포함되어도 작업을 중단하지 않습니다. 일부만 삭제할 수 있는 경우에도 가능한 대상을 삭제합니다.

Bulk deletion now continues when the game includes related objects outside the selection. If only part of the selection can be deleted, Copy It proceeds with the available deletions.

# 0.6.13

기존 도로에 연결되거나 주변 교차로와 도로 부속 요소가 갱신되는 위치에도 복사본을 배치할 수 있습니다. 게임의 배치 오류 무시 설정을 따르며, 작은 위치·각도 보정이나 같은 표면의 꼭짓점 순서 차이로 복사가 막히는 경우를 줄였습니다.

Copies can now be placed where they connect to existing roads or update nearby junctions and road details. Copy It respects the game's placement error override and allows minor alignment adjustments and equivalent surface outlines.

# 0.6.11

복사 미리보기를 움직일 때 로그가 과도하게 쌓이던 문제를 줄였습니다. 게임의 로그 출력 오류가 복사 미리보기에 영향을 주지 않도록 수정했습니다.

Reduced repeated log entries while moving the copy preview. Game logging errors can no longer interrupt Copy It's preview through its diagnostic output.

# 0.6.10

게임 1.7.0f1에서 오브젝트를 다시 복사할 수 있습니다. 수목 나이, 색상 변형, 표면의 부지 위·아래 설정도 함께 복사합니다.

Object copying works again on game version 1.7.0f1. Copies retain tree age, color variations and surface layering.

# Copy It 0.6.9

한국어와 중국어 간체 등에서 Copy It 패널의 글자가 네모로 표시될 수 있던 문제를 수정했습니다. 패널 제목, 버튼, 목록, 드롭다운이 게임의 언어별 글꼴을 사용합니다.

Fixed missing characters that could appear as boxes in the Copy It panel, including in Korean and Simplified Chinese. Panel titles, buttons, lists and dropdowns now use the game's language-specific fonts.

# Copy It 0.6.8

게임을 시작할 때 Copy It의 초기화 오류로 다른 모드와 도구 패널까지 불러오지 못할 수 있던 문제를 수정했습니다.

Fixed an issue where Copy It could interrupt startup and prevent other mods and tool panels from loading.

# Copy It 0.6.7

- 박스나 다각형으로 최대 1,024개의 오브젝트를 한 번에 골라 복사할 수 있습니다. 도로와 장식용 넷레인만 고르면 최대 1,024구간까지 복사할 수 있습니다.
- 도로와 넷레인이 한 지점에 많이 모인 곳에서는 복사 미리보기에서 같은 구간을 반복해서 찾는 작업을 줄였습니다.
- 복사 도구와 설정을 22개 언어로 사용할 수 있습니다. 기본값은 게임 언어이며, 옵션에서 원하는 언어를 따로 고를 수 있습니다. 패널 글꼴도 게임 언어에 맞춰 표시됩니다.

- Use box or polygon selection to copy up to 1,024 objects at once. A selection made entirely of roads and decorative net lanes can contain up to 1,024 segments.
- The placement preview does less repeated work when many roads or decorative lanes meet at the same point.
- Use the tool and its settings in 22 languages. Copy It follows your game language by default, or you can choose another language in Options. Panel text now uses the game's font for the active game language.

# 0.6.6

Move It에서 선택한 오브젝트를 Ctrl+C로 복사할 수 있습니다. 데코 넷레인이 기존 도로에 영향을 주지 않아도 배치가 차단되던 조건을 완화했습니다. 복사할 유형은 체크 목록에서, 높이 기준은 드롭다운에서 고르세요. 회전값 옆 버튼으로 원래 방향을 복원할 수 있습니다.

Press Ctrl+C to copy a Move It selection. Decorative netlanes can now be placed in more locations without changing existing roads. Choose object types from a checklist and height mode from a dropdown. Reset the preview to its original orientation with the button beside Rotation.

# 0.6.4

Cities: Skylines II 1.6.4f1 호환성: 현재 배치·불도저 API를 검토하고 Game.dll 변경으로 기능 초기화가 중단되던 문제를 수정했습니다. 이전 검토 빌드와 미검토 빌드 보호 차단은 유지합니다.
Reviewed current placement/bulldozer APIs and enabled the 1.6.4f1 game build. Previous reviewed build support and protection against unreviewed builds remain. Gameplay testing was not performed.

# 0.6.3

넷레인 복사 시 변경 없는 기존 네트워크 참조로 인해 배치가 차단되던 조건을 수정했습니다. 실제 변경·외부 연결 보호 검사는 유지합니다.
휠 회전을 제거하고 기본 카메라 줌을 복원했습니다. 우클릭 드래그 회전은 유지합니다.
아이콘 가독성을 개선하고, 우상단 메뉴 아이콘을 점선 선택 영역과 아이소메트릭 복제 오브젝트로 변경했습니다.

