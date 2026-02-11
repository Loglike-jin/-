# GitHub 사용 가이드 (커밋 오류 없이)

## GitHub Desktop 사용 (가장 쉬움 - 추천!)

### 장점
- ✅ 커밋 오류 없음 (자동으로 사용자 정보 설정)
- ✅ 클릭만으로 커밋/푸시 가능
- ✅ 시각적으로 변경사항 확인 가능
- ✅ Git 명령어 몰라도 사용 가능

### 설치 및 사용 방법

1. **다운로드**
   - https://desktop.github.com 방문
   - **Download for Windows** 클릭
   - 설치 파일 실행

2. **로그인**
   - GitHub 계정으로 로그인
   - (계정이 없으면 https://github.com 에서 먼저 가입)

3. **프로젝트 추가**
   - GitHub Desktop 실행
   - **File > Add Local Repository** 클릭
   - 프로젝트 폴더 선택: `c:\Users\skysh\로그라이크`
   - **Add repository** 클릭

4. **커밋하기**
   - 왼쪽에서 변경된 파일 확인
   - 하단에 커밋 메시지 입력 (예: "초기 커밋")
   - **Commit to main** 버튼 클릭
   - ✅ 끝! 사용자 정보는 자동으로 설정됨

5. **GitHub에 업로드**
   - **Publish repository** 버튼 클릭 (처음 한 번만)
   - 또는 **Push origin** 버튼 클릭 (이후 업로드)

## GitHub 웹사이트에서 직접 업로드

### 방법 1: GitHub 웹에서 파일 직접 업로드

1. **GitHub에 저장소 만들기**
   - https://github.com 로그인
   - 우측 상단 **+** → **New repository** 클릭
   - Repository name 입력 (예: `타로-로그라이크`)
   - **Public** 또는 **Private** 선택
   - **Create repository** 클릭

2. **파일 업로드**
   - 저장소 페이지에서 **uploading an existing file** 클릭
   - 또는 **Add file** → **Upload files** 클릭
   - 프로젝트 폴더에서 파일들을 드래그 앤 드롭
   - 하단에 커밋 메시지 입력
   - **Commit changes** 클릭

⚠️ **주의**: 이 방법은 큰 파일이나 많은 파일에는 부적합합니다.

### 방법 2: GitHub CLI 사용

1. **GitHub CLI 설치**
   - https://cli.github.com 방문
   - Windows용 다운로드 및 설치

2. **로그인**
   ```bash
   gh auth login
   ```

3. **저장소 만들고 업로드**
   ```bash
   cd "c:\Users\skysh\로그라이크"
   gh repo create 타로-로그라이크 --public --source=. --remote=origin --push
   ```

## Git 없이 GitHub 사용하기

### 방법: ZIP 파일로 업로드

1. **프로젝트 압축**
   - 프로젝트 폴더 우클릭 → **압축**
   - `로그라이크.zip` 생성

2. **GitHub에 저장소 만들기**
   - https://github.com → **New repository**

3. **Release로 업로드**
   - 저장소 페이지에서 **Releases** → **Create a new release**
   - **Tag version** 입력 (예: `v1.0`)
   - **Release title** 입력
   - ZIP 파일 드래그 앤 드롭
   - **Publish release** 클릭

⚠️ 이 방법은 백업용이며, 버전 관리 기능은 제한적입니다.

## GitHub Desktop vs Git 명령어 비교

| 기능 | GitHub Desktop | Git 명령어 |
|------|---------------|------------|
| 사용자 정보 설정 | 자동 | 수동 설정 필요 |
| 커밋 | 클릭 | 명령어 입력 |
| 푸시 | 클릭 | 명령어 입력 |
| 변경사항 확인 | 시각적 | 텍스트 |
| 브랜치 관리 | 쉬움 | 복잡함 |
| 학습 곡선 | 낮음 | 높음 |

## 추천 워크플로우

### 초보자용 (GitHub Desktop)
1. GitHub Desktop 설치
2. 프로젝트 추가
3. 작업 후 커밋/푸시 클릭
4. 끝!

### 고급 사용자용 (Git 명령어)
1. Git 사용자 정보 설정
2. `git add .`
3. `git commit -m "메시지"`
4. `git push`

## GitHub Desktop 설치 후 첫 사용

1. **프로젝트 추가**
   - File > Add Local Repository
   - 프로젝트 폴더 선택

2. **첫 커밋**
   - 변경된 파일 확인
   - 커밋 메시지 입력
   - Commit to main 클릭

3. **GitHub에 푸시**
   - Publish repository 클릭
   - 저장소 이름 확인
   - Public/Private 선택
   - Publish 클릭

4. **이후 사용**
   - 파일 수정 후
   - GitHub Desktop에서 변경사항 확인
   - 커밋 메시지 입력
   - Commit to main 클릭
   - Push origin 클릭

## 문제 해결

### GitHub Desktop에서도 커밋이 안 될 때
- GitHub Desktop 재시작
- GitHub 계정 재로그인
- 프로젝트 폴더 권한 확인

### GitHub에 업로드가 안 될 때
- 인터넷 연결 확인
- GitHub 계정 확인
- 저장소 권한 확인

## 다음 단계

GitHub Desktop 사용 시:
- ✅ 커밋 오류 없음
- ✅ 사용자 정보 자동 설정
- ✅ 시각적으로 쉬운 사용
- ✅ 버전 관리 자동화

**결론: GitHub Desktop 사용을 강력 추천합니다!**
