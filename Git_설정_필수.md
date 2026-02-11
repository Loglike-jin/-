# Git 커밋 오류 해결 방법

## 문제: "Author identity unknown"

로그를 보니 Git 사용자 정보가 설정되지 않아서 커밋이 실패하고 있습니다.

## 해결 방법

### 1단계: Git 사용자 정보 설정

**Cursor/VS Code 터미널에서 실행:**

```bash
git config --global user.name "당신의 이름"
git config --global user.email "당신의이메일@example.com"
```

**예시:**
```bash
git config --global user.name "홍길동"
git config --global user.email "hong@example.com"
```

또는 GitHub 이메일을 사용:
```bash
git config --global user.name "skysh"
git config --global user.email "skysh@users.noreply.github.com"
```

### 2단계: 설정 확인

```bash
git config --global user.name
git config --global user.email
```

### 3단계: 다시 커밋 시도

Cursor에서:
1. 소스 제어 패널 열기 (`Ctrl+Shift+G`)
2. 커밋 메시지 입력 (예: "초기 커밋")
3. **✓ Commit** 클릭

또는 터미널에서:
```bash
git commit -m "초기 커밋"
```

## GitHub 이메일 찾는 방법

1. GitHub 로그인
2. 우측 상단 프로필 클릭 → **Settings**
3. 왼쪽 메뉴에서 **Emails** 클릭
4. "Keep my email addresses private"가 체크되어 있으면:
   - `사용자이름@users.noreply.github.com` 형식의 이메일 사용
5. 체크 해제되어 있으면 실제 이메일 주소 사용

## 로컬 저장소에만 설정하기 (선택사항)

전체 시스템이 아닌 이 프로젝트에만 설정하려면 `--global` 없이:

```bash
git config user.name "당신의 이름"
git config user.email "당신의이메일@example.com"
```

## 다음 단계

사용자 정보 설정 후:
1. 첫 커밋 만들기
2. GitHub에 저장소 만들기
3. 원격 저장소 연결 (`git remote add origin ...`)
4. 푸시하기 (`git push -u origin main`)
