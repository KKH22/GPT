# Timer Bar App

Windows Forms 기반 타이머 프로그램입니다. 시/분/초 단위로 시간을 증감할 수 있고, 진행 상태는 가로 bar 형태로 표시됩니다. 항상 위에 고정되는 옵션을 포함합니다.

## 실행 방법

### 개발 실행

```bash
dotnet run --project TimerBarApp/TimerBarApp.csproj
```

### 단일 실행 파일(EXE) 만들기

```bash
dotnet publish TimerBarApp/TimerBarApp.csproj -c Release -r win-x64 \
  -p:PublishSingleFile=true -p:SelfContained=true
```

빌드 결과는 `TimerBarApp/bin/Release/net6.0-windows/win-x64/publish/`에 생성됩니다.
