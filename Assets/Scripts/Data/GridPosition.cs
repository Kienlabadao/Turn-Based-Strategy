public struct GridPosition {
    public int x;
    public int z;

    public GridPosition(int x, int z) {
        this.x = x;
        this.z = z;
    }

    public override readonly string ToString() {
        return $"x: {x}; z: {z}";
    }
}
