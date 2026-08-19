using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class SingleRankData
{
    public string playerName;
    public int score;
    public float time;

    public SingleRankData()
    {

    }

    public SingleRankData(string name , int score, float time)
    {
        this.playerName = name;
        this.score = score;
        this.time = time;
    }
}

public class RankData
{
    public List<SingleRankData> rankDataList;
}
