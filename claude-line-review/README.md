# 지적 사항마다 파일명과 줄 번호 받기

Get a file path and line number for every finding in a Claude code review, then check it against Git diff.

7줄짜리 파일에 버그를 하나 넣고, Claude가 말한 위치가 Git diff의 줄 번호와 같은지 확인하는 실습이에요.

## 파일

- `setup.ps1`: 연습용 저장소 `line-review`를 만들고 `calc.py`에 버그를 넣어요.
- `review_prompt.txt`: 파일명과 줄 번호를 적게 하는 검수 프롬프트예요.
- `recheck_prompt.txt`: 위치가 틀렸을 때 다시 요청하는 프롬프트예요.

## 준비물

- Windows와 [Git](https://git-scm.com/downloads/win). Git 2.56.1과 Windows PowerShell 5.1에서 확인했어요.
- 아래 둘 중 하나
  - 무료 Claude 채팅([claude.ai](https://claude.ai))
  - Claude Code. Pro 이상의 구독이나 Console 계정이 필요해요. 2.1.326과 2.1.358에서 확인했어요.

## 1. 연습용 저장소 만들기

이 폴더에서 PowerShell을 열고 실행해요. `-ExecutionPolicy Bypass`는 이번 실행에만 적용돼요. 실행하기 전에 `setup.ps1`의 내용을 먼저 읽어 보세요.

```powershell
powershell -ExecutionPolicy Bypass -File .\setup.ps1
cd line-review
```

`line-review` 폴더가 이미 있으면 아무것도 바꾸지 않고 멈춰요. 처음부터 다시 하려면 그 폴더를 지우고 실행하세요.

## 2. 정답 위치 확인하기

```powershell
$before = git --no-pager diff -U0 HEAD -- calc.py | Out-String
$before
$i = 0; Get-Content calc.py | ForEach-Object { $i++; "${i}: $_" }
```

출력에서 아래 부분을 찾으세요. `+7`이니 버그는 지금 파일의 7번 줄에 있어요.

```diff
@@ -6 +7 @@ def total(a, b):
-    return a + b
+    return a - b
```

## 3. 검수 요청하기

**무료 Claude 채팅**

새 채팅에 `review_prompt.txt`의 내용을 붙여 넣어요. 그 아래에 다음 한 줄과 2번의 출력 전체를 이어 붙여서 보내요.

```text
The diff and numbered file are pasted below.
```

**Claude Code**

`line-review` 폴더에서 Plan 모드로 시작하고 `review_prompt.txt`의 내용을 붙여 넣어요.

```powershell
claude --permission-mode plan
```

폴더를 믿는지 물으면 방금 만든 폴더인지 확인하고 `Yes, I trust this folder`를 골라요.

## 4. 결과 확인

| 항목 | 기대 결과 |
| --- | --- |
| 위치 | `calc.py:7` |
| 바뀐 코드 | `a + b` → `a - b` |
| 어긴 요구사항 | 두 수의 합을 돌려주기 |
| 수정 제안 | `a + b`로 되돌리기 |

문장은 실행할 때마다 달라질 수 있어요. Claude Code를 썼다면 `/exit`로 나온 뒤 같은 터미널에서 파일이 그대로인지 확인해요. `True`가 나오면 돼요.

```powershell
$after = git --no-pager diff -U0 HEAD -- calc.py | Out-String
$before -eq $after
```

`calc.py:6`이라고 답하면 이전 파일의 번호를 쓴 거예요. `recheck_prompt.txt`의 내용을 보내 다시 요청하세요.

## 범위

위치 확인만 다뤄요. 줄 번호가 맞아도 지적 내용은 틀릴 수 있으니, 고치기 전에 요구사항과 코드를 직접 비교하세요.
