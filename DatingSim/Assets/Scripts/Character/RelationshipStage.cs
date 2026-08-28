namespace DatingSim.Character
{
    /// <summary>관계 단계. 숫자(호감도)는 내부 데이터, 플레이어에게는 이 단계의 "반응 변화"로 체감시킨다.</summary>
    public enum RelationshipStage
    {
        Stranger = 0,
        Acquaintance = 1,
        Interested = 2,
        Close = 3,
        Dating = 4,
        Special = 5
    }
}
