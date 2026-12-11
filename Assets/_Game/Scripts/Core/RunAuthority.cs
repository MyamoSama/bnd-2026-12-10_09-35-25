/// <summary>
/// "이 게임의 진행(아이템 생성, 줍기 판정, 층 클리어 판정 등)을 결정할 권한이 있는가?"를
/// 한 곳에서 판단하는 스위치입니다.
///
/// - 1인 테스트(현재): 항상 true. 내 PC가 모든 것을 결정합니다.
/// - 온라인(나중): 서버(호스트)일 때만 true가 되도록 이 한 줄만 바꾸면,
///   이 값을 사용하는 모든 코드가 자동으로 "서버 전용"이 됩니다.
/// </summary>
public static class RunAuthority
{
    public static bool HasAuthority => true;
}
