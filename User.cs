// See https://aka.ms/new-console-template for more information
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public class User
{
    [BsonId]
    [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
    public string Id { get; set; }
    public string Login { get; set; }
    public string Password { get; set; }

    [BsonRepresentation(BsonType.DateTime)]
    public DateTime CreatedAt { get; set; }

    [BsonRepresentation(BsonType.DateTime)]
    public DateTime UpdateAt { get; set; }
    public bool IsActive { get; set; }

    public User(string login, string password)
    {
        Login = login;
        Password = password;
        CreatedAt = DateTime.Now;
        UpdateAt = DateTime.Now;
        IsActive = true;
    }

    public User() { }

    public override string? ToString()
    {
        return $"Id: {Id}\nLogin: {Login}\nData de Criacao: {CreatedAt}\nUltima Atualização: {UpdateAt}\nSenha: {Password}\nAtivo? {IsActive}";
    }
}