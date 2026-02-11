# Git 커밋 안 될 때 다른 방법들

## 방법 1: Cursor/VS Code UI에서 직접 설정

### Git 사용자 정보를 UI에서 설정
1. **Ctrl+Shift+P** (또는 **F1**) 눌러서 명령 팔레트 열기
2. `Git: Open Global Settings` 입력 후 선택
3. 또는 `Git: Open Repository Settings` (프로젝트에만 적용)
4. `git.config` 파일이 열리면 다음 추가:
   ```
   [user]
       name = 당신의 이름
       email = 당신의이메일@example.com
   ```

## 방법 2: 커밋 시 임시로 사용자 정보 지정

터미널에서 커밋할 때마다 사용자 정보를 지정:

```bash
git -c user.name="당신의 이름" -c user.email="당신의이메일@example.com" commit -m "커밋 메시지"
```

또는 환경 변수 사용:
```bash
# Windows PowerShell
$env:GIT_AUTHOR_NAME="당신의 이름"
$env:GIT_AUTHOR_EMAIL="당신의이메일@example.com"
git commit -m "커밋 메시지"
```

## 방법 3: Git 설정 파일 직접 편집

### 전역 설정 (모든 프로젝트에 적용)
1. 파일 탐색기에서 `C:\Users\skysh\.gitconfig` 파일 찾기
2. 메모장으로 열기
3. 다음 내용 추가/수정:
   ```ini
   [user]
       name = 당신의 이름
       email = 당신의이메일@example.com
   ```
4. 저장

### 프로젝트별 설정 (이 프로젝트에만 적용)
1. 프로젝트 폴더에 `.git/config` 파일 찾기
2. 메모장으로 열기
3. `[user]` 섹션 추가:
   ```ini
   [user]
       name = 당신의 이름
       email = 당신의이메일@example.com
   ```
4. 저장

## 방법 4: Git 없이 백업하는 방법

### 방법 A: Windows 파일 히스토리 사용
1. **설정** → **업데이트 및 보안** → **백업**
2. **파일 히스토리로 백업** 켜기
3. 자동으로 파일 변경사항이 백업됨
4. 이전 버전 복구 가능

### 방법 B: 수동 폴더 복사
```bash
# 프로젝트 폴더를 다른 위치에 복사
# 예: c:\Users\skysh\로그라이크_백업_20260212
```

### 방법 C: 압축 파일로 백업
1. 프로젝트 폴더 우클릭
2. **압축** 또는 **보내기** → **압축(ZIP) 폴더**
3. 날짜별로 이름 변경하여 저장
4. 예: `로그라이크_20260212.zip`

### 방법 D: OneDrive/Google Drive 동기화
1. 프로젝트 폴더를 OneDrive나 Google Drive에 복사
2. 자동 동기화로 백업됨
3. 버전 히스토리 기능 사용 가능

## 방법 5: Unity Cloud Build 사용 (Unity Pro 필요)

Unity Pro가 있다면:
1. Unity Hub에서 프로젝트 열기
2. **Cloud Build** 서비스 사용
3. 자동 백업 및 버전 관리

## 방법 6: Git GUI 프로그램 사용

### GitHub Desktop
1. https://desktop.github.com 다운로드
2. 설치 후 GitHub 계정 로그인
3. 프로젝트 폴더 열기
4. UI에서 사용자 정보 자동 설정됨
5. 클릭만으로 커밋/푸시 가능

### SourceTree
1. https://www.sourcetreeapp.com 다운로드
2. Git GUI로 더 쉬운 사용

## 방법 7: Cursor에서 Git 설정 무시하고 커밋

### 임시 해결책: 빈 커밋 만들기
```bash
# 사용자 정보 없이 강제 커밋 (권장하지 않음)
git commit --allow-empty -m "초기 커밋" --author="이름 <email@example.com>"
```

## 방법 8: Git 없이 버전 관리 (간단한 스크립트)

### PowerShell 스크립트로 자동 백업
프로젝트 폴더에 `backup.ps1` 파일 만들기:

```powershell
$date = Get-Date -Format "yyyyMMdd_HHmmss"
$backupPath = "C:\Backups\로그라이크_$date"
New-Item -ItemType Directory -Path $backupPath -Force
Copy-Item -Path ".\*" -Destination $backupPath -Recurse -Exclude @(".git", "Library", "Temp", "Logs")
Write-Host "백업 완료: $backupPath"
```

실행:
```powershell
.\backup.ps1
```

## 추천 방법

**가장 쉬운 방법:**
1. **GitHub Desktop** 사용 (GUI로 쉽게 사용 가능)
2. 또는 **Cursor 명령 팔레트**에서 `Git: Open Global Settings`로 설정 파일 열기

**가장 빠른 방법:**
- 터미널에서 한 줄로 설정:
  ```bash
  git config --global user.name "이름" && git config --global user.email "이메일"
  ```

**백업만 필요하다면:**
- **OneDrive/Google Drive**에 프로젝트 폴더 동기화
- 또는 **수동 ZIP 백업** (날짜별로)

## 문제 해결 체크리스트

1. ✅ Git이 설치되어 있는가? (`git --version`)
2. ✅ Git 저장소가 초기화되었는가? (`.git` 폴더 존재)
3. ✅ 사용자 정보가 설정되었는가? (`git config user.name`)
4. ✅ 파일이 스테이징되었는가? (`git status`)
5. ✅ 커밋 메시지가 입력되었는가?

## 빠른 해결 (복사해서 실행)

```bash
# 1. 사용자 정보 설정 (이름과 이메일만 바꾸세요)
git config --global user.name "skysh"
git config --global user.email "skysh@users.noreply.github.com"

# 2. 확인
git config --global user.name
git config --global user.email

# 3. 커밋
git commit -m "초기 커밋"
```
