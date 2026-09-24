namespace GameKit.Tables
{
    // 테이블 행 하나의 공통 부모. 모든 테이블은 Id로 행을 가른다(TableSet이 이 Key로 찾는다)
    public abstract class Table
    {
        public abstract object Key { get; }
    }

    // Id는 string 또는 int
    public abstract class Table<TId> : Table
    {
        public TId Id { get; set; }
        public override object Key => Id;
    }
}
