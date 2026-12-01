public class Relationship
{
    private string _name;
    private int _points; 
    private const int RELATIONSHIP_CAP_VALUE = 100;
    private const int RELATIONSHIP_LEVEL1 = 10;
    private const int RELATIONSHIP_LEVEL2 = 30;
    private const int RELATIONSHIP_LEVEL3 = 50;
    private const int RELATIONSHIP_LEVEL4 = 70;
    private const int RELATIONSHIP_LEVEL5 = 100;
    
    public Relationship(string name, int points) //Add Favourites and Dislikes
    {
        _name = name;
        _points = points;
        if (_points > RELATIONSHIP_LEVEL5) 
            _points = RELATIONSHIP_LEVEL5;
    }

    
    public RelationshipType GetRelationshipType()
    {
        return _points switch
        {
            < RELATIONSHIP_LEVEL1 => RelationshipType.Unknown,
            < RELATIONSHIP_LEVEL2 => RelationshipType.Acquaintance,
            < RELATIONSHIP_LEVEL3 => RelationshipType.Friend,
            < RELATIONSHIP_LEVEL4 => RelationshipType.InLove,
            < RELATIONSHIP_LEVEL5 => RelationshipType.Dating,
            _ => RelationshipType.Married
        };
    }
}