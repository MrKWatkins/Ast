namespace MrKWatkins.Ast.Position;

internal sealed class NonePosition : SourcePosition<NonePosition>
{
    public override NonePosition Combine(NonePosition other) => this;

    public override NonePosition CreateZeroWidthPrefix() => this;

    public override bool Equals(SourcePosition? other) => ReferenceEquals(this, other);

    public override int GetHashCode() => 0;
}