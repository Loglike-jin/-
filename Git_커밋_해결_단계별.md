# Git 커밋 오류 해결 - 단계별 가이드

## 현재 상황
- ✅ Git 저장소 초기화됨
- ✅ 파일들이 스테이징됨
- ❌ 커밋 실패: "Author identity unknown"

## 해결 방법 (가장 쉬운 순서대로)

### 방법 1: Cursor 명령 팔레트 사용 (가장 쉬움)

1. **Ctrl+Shift+P** (또는 **F1**) 눌러서 명령 팔레트 열기
2. `Git: Open Global Settings` 입력 후 **Enter**
3. 열린 파일에 다음 내용 추가:
   ```ini
   [user]
       name = skysh
       email = skysh@users.noreply.github.com
   ```
4. **Ctrl+S**로 저장
5. Cursor에서 다시 커밋 시도

### 방법 2: Cursor 터미널에서 한 줄로 설정

1. Cursor에서 **터미널 열기** (`Ctrl+`` 또는 `View > Terminal`)
2. 다음 명령어 복사해서 붙여넣기 (한 줄씩):
   ```bash
   git config --global user.name "skysh"
   ```
   ```bash
   git config --global user.email "skysh@users.noreply.github.com"
   ```
3. 각각 **Enter** 누르기
4. 설정 확인:
   ```bash
   git config --global user.name
   git config --global user.email
   ```
5. Cursor에서 다시 커밋 시도

### 방법 3: 파일 직접 편집

1. 파일 탐색기에서 `C:\Users\skysh\.gitconfig` 파일 찾기
   - 숨김 파일일 수 있으므로 "숨김 항목 표시" 켜기
2. 메모장으로 열기
3. 파일이 비어있거나 내용이 있으면, 다음 추가/수정:
   ```ini
   [user]
       name = skysh
       email = skysh@users.noreply.github.com
   ```
4. 저장
5. Cursor 재시작 후 커밋 시도

### 방법 4: GitHub Desktop 사용 (GUI - 추천)

1. https://desktop.github.com 방문
2. **Download for Windows** 클릭
3. 설치 후 실행
4. GitHub 계정으로 로그인
5. **File > Add Local Repository** 클릭
6. 프로젝트 폴더 선택: `c:\Users\skysh\로그라이크`
7. 사용자 정보가 자동으로 설정됨
8. 왼쪽에서 변경된 파일 확인
9. 하단에 커밋 메시지 입력 (예: "초기 커밋")
10. **Commit to main** 버튼 클릭

## 설정 확인 방법

터미널에서:
```bash
git config --global --list
```

또는:
```bash
git config --global user.name
git config --global user.email
```

값이 나오면 설정 성공!

## 커밋 재시도

설정 후 Cursor에서:
1. 소스 제어 패널 열기 (`Ctrl+Shift+G`)
2. 커밋 메시지 입력 (예: "초기 커밋")
3. **✓ Commit** 클릭

또는 터미널에서:
```bash
git commit -m "초기 커밋"
```

## 문제가 계속되면

### 체크리스트:
- [ ] Git이 설치되어 있는가? (`git --version`)
- [ ] 사용자 이름이 설정되었는가? (`git config --global user.name`)
- [ ] 이메일이 설정되었는가? (`git config --global user.email`)
- [ ] Cursor를 재시작했는가?

### 디버깅:
```bash
# 모든 Git 설정 보기
git config --global --list

# 특정 설정 확인
git config --global user.name
git config --global user.email

# 설정 삭제 후 다시 설정
git config --global --unset user.name
git config --global --unset user.email
git config --global user.name "skysh"
git config --global user.email "skysh@users.noreply.github.com"
```

## 빠른 해결 (복사해서 실행)

터미널에 다음을 한 줄씩 복사해서 실행:

```bash
git config --global user.name "skysh"
git config --global user.email "skysh@users.noreply.github.com"
git config --global --list
git commit -m "초기 커밋"
```

## GitHub 이메일 찾기

1. GitHub 로그인
2. 우측 상단 프로필 → **Settings**
3. 왼쪽 메뉴 **Emails**
4. "Keep my email addresses private" 체크 여부 확인:
   - **체크됨**: `skysh@users.noreply.github.com` 형식 사용
   - **체크 안됨**: 실제 이메일 주소 사용

## 다음 단계 (커밋 성공 후)

1. GitHub에 저장소 만들기
2. 원격 저장소 연결:
   ```bash
   git remote add origin https://github.com/사용자이름/저장소이름.git
   ```
3. 푸시:
   ```bash
   git push -u origin main
   ```
