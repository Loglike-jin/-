# Git & GitHub 사용 가이드

## Git과 GitHub의 차이

- **Git**: 로컬에서 버전 관리를 하는 도구 (컴퓨터에 설치 필요)
- **GitHub**: Git 저장소를 인터넷에 올려서 백업/공유하는 서비스

## 1단계: Git 설치 확인

### Windows에서 Git 설치 확인
1. **명령 프롬프트** 또는 **PowerShell** 열기
2. 다음 명령어 입력:
   ```
   git --version
   ```
3. 버전이 나오면 설치됨, 오류가 나오면 설치 필요

### Git 설치 방법
1. https://git-scm.com/download/win 방문
2. 다운로드 후 설치 (기본 설정으로 진행)
3. 설치 후 컴퓨터 재시작

## 2단계: 프로젝트에 Git 초기화 (로컬 저장소 만들기)

### 방법 1: 명령어로 초기화
1. 프로젝트 폴더로 이동:
   ```
   cd "c:\Users\skysh\로그라이크"
   ```
2. Git 초기화:
   ```
   git init
   ```
3. 첫 번째 커밋 만들기:
   ```
   git add .
   git commit -m "초기 커밋"
   ```

### 방법 2: Visual Studio Code / Cursor에서 초기화
1. Cursor에서 프로젝트 열기
2. 왼쪽 사이드바에서 **소스 제어** 아이콘 클릭 (또는 `Ctrl+Shift+G`)
3. **"Initialize Repository"** 클릭
4. 파일들을 스테이징하고 첫 커밋 만들기

## 3단계: GitHub에 저장소 만들기 (원격 백업)

### GitHub 계정 만들기 (없는 경우)
1. https://github.com 방문
2. **Sign up** 클릭하여 계정 생성

### GitHub에 새 저장소 만들기
1. GitHub 로그인 후 우측 상단 **+** → **New repository** 클릭
2. Repository name 입력 (예: `타로-로그라이크`)
3. **Public** 또는 **Private** 선택
4. **Initialize this repository with a README** 체크 해제 (이미 프로젝트가 있으므로)
5. **Create repository** 클릭

## 4단계: 로컬 저장소를 GitHub에 연결

GitHub에서 저장소를 만든 후 나오는 화면에서 다음 명령어를 복사:

```bash
git remote add origin https://github.com/사용자이름/저장소이름.git
git branch -M main
git push -u origin main
```

또는 SSH를 사용하는 경우:
```bash
git remote add origin git@github.com:사용자이름/저장소이름.git
git branch -M main
git push -u origin main
```

## 5단계: 일상적인 사용 방법

### 변경사항 저장 (커밋)
```bash
# 변경된 파일 확인
git status

# 모든 변경사항 스테이징
git add .

# 또는 특정 파일만
git add Assets/Scripts/SimpleCharacterController.cs

# 커밋 (변경사항 저장)
git commit -m "점프 시스템 개선"

# GitHub에 업로드
git push
```

### 이전 상태로 되돌리기
```bash
# 최근 커밋 목록 보기
git log --oneline

# 특정 커밋으로 되돌리기
git checkout 커밋해시

# 최신 상태로 돌아오기
git checkout main

# 파일을 이전 상태로 되돌리기 (변경사항 버리기)
git checkout -- 파일경로

# 마지막 커밋 취소 (변경사항은 유지)
git reset --soft HEAD~1
```

### GitHub에서 코드 가져오기
```bash
# 최신 변경사항 가져오기
git pull

# 다른 컴퓨터에서 프로젝트 클론
git clone https://github.com/사용자이름/저장소이름.git
```

## 6단계: Cursor/VS Code에서 Git 사용하기

### 간단한 방법
1. **소스 제어** 패널 열기 (`Ctrl+Shift+G`)
2. 변경된 파일이 자동으로 표시됨
3. 파일 옆의 **+** 클릭하여 스테이징
4. 위쪽 메시지 입력란에 커밋 메시지 입력
5. **✓ Commit** 클릭
6. **...** 메뉴 → **Push** 클릭하여 GitHub에 업로드

### 브랜치 만들기 (실험적 기능 테스트용)
1. 소스 제어 패널에서 **...** 메뉴
2. **Branch** → **Create Branch**
3. 브랜치 이름 입력 (예: `feature-jump-system`)
4. 작업 후 커밋하고 GitHub에 푸시
5. 나중에 `main` 브랜치로 병합

## 자주 사용하는 Git 명령어

```bash
# 상태 확인
git status

# 변경사항 보기
git diff

# 커밋 히스토리 보기
git log --oneline --graph

# 원격 저장소 확인
git remote -v

# 원격 저장소 변경사항 가져오기
git fetch

# 원격 저장소와 동기화
git pull

# 변경사항 업로드
git push

# 특정 파일만 되돌리기
git checkout HEAD -- 파일경로

# 모든 변경사항 버리기 (주의!)
git reset --hard HEAD
```

## 주의사항

⚠️ **중요:**
- `git reset --hard`는 변경사항을 완전히 삭제하므로 신중하게 사용
- 중요한 작업 전에는 항상 커밋하고 푸시
- `.gitignore` 파일에 Unity 생성 파일들이 제외되어 있는지 확인 (이미 생성됨)

## 문제 해결

### GitHub 인증 오류
```bash
# GitHub Personal Access Token 사용 필요
# Settings → Developer settings → Personal access tokens → Generate new token
# 토큰 생성 후 비밀번호 대신 사용
```

### 충돌 해결
```bash
# 충돌 발생 시
git pull
# 충돌 파일 수정 후
git add .
git commit -m "충돌 해결"
git push
```

## 추천 워크플로우

1. **작업 시작 전**: `git pull`로 최신 상태 가져오기
2. **작업 중**: 자주 커밋하기 (작은 단위로)
3. **작업 완료 후**: `git push`로 GitHub에 백업
4. **문제 발생 시**: `git log`로 이전 커밋 확인 후 되돌리기

## 추가 리소스

- Git 공식 문서: https://git-scm.com/doc
- GitHub 가이드: https://guides.github.com
- Visual Studio Code Git 가이드: https://code.visualstudio.com/docs/editor/versioncontrol
