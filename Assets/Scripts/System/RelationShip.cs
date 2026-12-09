using System.Collections.Generic;
using UnityEngine;

public class Relationship
{
    private string _name;
    private int _points; 
    private readonly List<Gift> _favourites;
    private readonly List<Gift> _dislikes;
    private const int RELATIONSHIP_MAX_VALUE = 100;
    private const int RELATIONSHIP_MIN_VALUE = 0;
    private const int RELATIONSHIP_LEVEL1 = 10;
    private const int RELATIONSHIP_LEVEL2 = 30;
    private const int RELATIONSHIP_LEVEL3 = 50;
    private const int RELATIONSHIP_LEVEL4 = 70;
    private const int RELATIONSHIP_LEVEL5 = 100;
    
    public Relationship(NPCData data) //Add Favourites and Dislikes
    {
        _name = data.Name;
        _points = data.Points;
        _points = Mathf.Clamp(_points, RELATIONSHIP_MIN_VALUE, RELATIONSHIP_MAX_VALUE);
        _favourites = data.Favourites;
        _dislikes = data.Dislikes;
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

    public bool TryReceiveGift()
    {
        //RECEIVED TODAY? RETURN FALSE;
        return true;
    }

    public bool? DoesTheyLike(ItemData item)
    {
        foreach (Gift gift in _favourites)
            if (gift.Item == item) 
            {
                UpgradeRelationship(gift.SentimentalValue);
                return true;
            }
        foreach (Gift gift in _dislikes)
            if (gift.Item == item) 
            {
                UpgradeRelationship(gift.SentimentalValue);
                return false;
            }
        
        return null;
    }

    private void UpgradeRelationship(int value)
    {
        _points += value;
        _points = Mathf.Clamp(_points, RELATIONSHIP_MIN_VALUE, RELATIONSHIP_MAX_VALUE);
    }
}