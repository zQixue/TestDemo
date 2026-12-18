using System;

public class StateScriptAttribute : Attribute
{
    public uint uID { get; private set; }
    public int ID { get; private set; }
    public string Name { get; private set; }

    public StateScriptAttribute(uint id)
    {
        uID = id;
    }

    public StateScriptAttribute(int id)
    {
        ID = id;
    }

    public StateScriptAttribute(string name)
    {
        Name = name;
    }
}