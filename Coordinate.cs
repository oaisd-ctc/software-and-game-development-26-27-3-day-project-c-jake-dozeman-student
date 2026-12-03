public class Coordinate
{
    private string[] point;
    private bool isHit;

    public Coordinate(string[] point, bool isHit)
    {
        this.point = point;
        this.isHit = isHit;
    }

    public string[] GetPoint()
    {
        return point;
    }

    public bool GetIsHit()
    {
        return isHit;
    }

    public void SetIsHit(bool newIsHit)
    {
        isHit = newIsHit;
    }
}