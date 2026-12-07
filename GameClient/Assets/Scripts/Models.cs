using System;

[Serializable]
public sealed class LoginRequest
{
    public string username;
    public string password;
}

[Serializable]
public sealed class LoginResponse
{
    public string token;
    public string username;
    public string role;
}

[Serializable]
public sealed class AccountDto
{
    public int id;
    public string username;
    public string role;
    public string accountCode;
    public int balance;
}

[Serializable]
public sealed class ClassDto
{
    public int id;
    public string name;
    public int baseHp;
    public int baseAttack;
    public int baseDefense;
    public int hpPerLevel;
    public int attackPerLevel;
    public int defensePerLevel;
}

[Serializable]
public sealed class CharacterDto
{
    public int id;
    public string name;
    public int classId;
    public string className;
    public int level;
    public int hp;
    public int attack;
    public int defense;
    public int accountId;
}

[Serializable]
public sealed class CreateCharacterRequest
{
    public string name;
    public int classId;
}

[Serializable]
public sealed class ErrorDto
{
    public string message;
}

[Serializable]
public sealed class ClassList
{
    public ClassDto[] items;
}

[Serializable]
public sealed class CharacterList
{
    public CharacterDto[] items;
}
