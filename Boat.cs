public class Boat
{
    private string name;
    private int length;
    private int damage;
    private Coordinate[] position;
    private bool isSunk;

    public Boat(string name, int length, int damage, Coordinate[] position)
    {
        this.name = name;
        this.length = length;
        this.damage = damage;
        this.position = position;
        isSunk = false;
    }

    public string GetName()
    {
        return name;
    }

    public int GetLength()
    {
        return length;
    }

    public int GetDamage()
    {
        return damage;
    }

    public Coordinate[] GetPosition()
    {
        return position;
    }

    public bool GetIsSunk()
    {
        return isSunk;
    }
}