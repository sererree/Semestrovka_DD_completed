using Npgsql;
using SemestrovkaDD.Models;

namespace SemestrovkaDD.Data;

public sealed class GameRepository(Database database)
{
    private readonly Database _database = database;

    public List<Hero> GetHeroes(string? search = null)
    {
        using var c = _database.OpenConnection();
using var cmd = new NpgsqlCommand(
    "SELECT id,name,dog_class,ability_description,ability_cost_paws,base_swords,base_bows,base_fireballs,base_shields,starts_with_key,ignores_traps,image_url FROM heroes ORDER BY id",
    c
);
search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();


using var r = cmd.ExecuteReader(); var rows = new List<Hero>();
        while (r.Read()) rows.Add(new Hero(r.GetInt32(0),r.GetString(1),r.GetString(2),r.GetString(3),r.GetInt32(4),r.GetInt32(5),r.GetInt32(6),r.GetInt32(7),r.GetInt32(8),r.GetBoolean(9),r.GetBoolean(10),r.IsDBNull(11)?null:r.GetString(11)));
        if (!string.IsNullOrWhiteSpace(search))
{
    search = search.Trim();

    rows = rows.Where(h =>
        h.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
        h.DogClass.Contains(search, StringComparison.OrdinalIgnoreCase)
    ).ToList();
}
        return rows;
    }
    public Hero? GetHero(int id) => GetHeroes().FirstOrDefault(x => x.Id == id);
    public void SaveHero(int? id, string name, string dogClass, string description, int paws, int swords, int bows, int fireballs, int shields)
    {
        using var c = _database.OpenConnection();
        var sql = id.HasValue ? "UPDATE heroes SET name=@n,dog_class=@cl,ability_description=@d,ability_cost_paws=@p,base_swords=@s,base_bows=@b,base_fireballs=@f,base_shields=@sh WHERE id=@id" : "INSERT INTO heroes(name,dog_class,ability_description,ability_cost_paws,base_swords,base_bows,base_fireballs,base_shields) VALUES(@n,@cl,@d,@p,@s,@b,@f,@sh)";
        using var cmd = new NpgsqlCommand(sql,c); cmd.Parameters.AddWithValue("n",name);cmd.Parameters.AddWithValue("cl",dogClass);cmd.Parameters.AddWithValue("d",description);cmd.Parameters.AddWithValue("p",paws);cmd.Parameters.AddWithValue("s",swords);cmd.Parameters.AddWithValue("b",bows);cmd.Parameters.AddWithValue("f",fireballs);cmd.Parameters.AddWithValue("sh",shields);if(id.HasValue)cmd.Parameters.AddWithValue("id",id.Value);cmd.ExecuteNonQuery();
    }
    public void DeleteHero(int id) { using var c=_database.OpenConnection(); using var cmd=new NpgsqlCommand("DELETE FROM heroes WHERE id=@id",c);cmd.Parameters.AddWithValue("id",id);cmd.ExecuteNonQuery(); }
    public List<RoomCard> GetRoomCards() { using var c=_database.OpenConnection();using var cmd=new NpgsqlCommand("SELECT id,name,card_type,copies_count,coins_reward,damage,description FROM room_cards ORDER BY card_type,name",c);using var r=cmd.ExecuteReader();var a=new List<RoomCard>();while(r.Read())a.Add(new(r.GetInt32(0),r.GetString(1),r.GetString(2),r.GetInt32(3),r.GetInt32(4),r.GetInt32(5),r.GetString(6)));return a; }
    public List<Quest> GetQuests() { using var c=_database.OpenConnection();using var cmd=new NpgsqlCommand("SELECT id,title,quest_type,coins_reward,description FROM quests ORDER BY id",c);using var r=cmd.ExecuteReader();var a=new List<Quest>();while(r.Read())a.Add(new(r.GetInt32(0),r.GetString(1),r.GetString(2),r.GetInt32(3),r.GetString(4)));return a; }
    public List<Potion> GetPotions() { using var c=_database.OpenConnection();using var cmd=new NpgsqlCommand("SELECT id,title,bonus_symbol,copies_count,description FROM potions ORDER BY id",c);using var r=cmd.ExecuteReader();var a=new List<Potion>();while(r.Read())a.Add(new(r.GetInt32(0),r.GetString(1),r.GetString(2),r.GetInt32(3),r.GetString(4)));return a; }
    public List<RuleSection> GetRules() { using var c=_database.OpenConnection();using var cmd=new NpgsqlCommand("SELECT id,slug,title,content_html,sort_order FROM rule_sections ORDER BY sort_order,id",c);using var r=cmd.ExecuteReader();var a=new List<RuleSection>();while(r.Read())a.Add(new(r.GetInt32(0),r.GetString(1),r.GetString(2),r.GetString(3),r.GetInt32(4)));return a; }
    public UserAccount? FindUser(string login) { using var c=_database.OpenConnection();using var cmd=new NpgsqlCommand("SELECT id,username,email,role,favorite_hero_id FROM users WHERE lower(username)=lower(@v) OR lower(email)=lower(@v) LIMIT 1",c);cmd.Parameters.AddWithValue("v",login);using var r=cmd.ExecuteReader();return r.Read()?new(r.GetInt32(0),r.GetString(1),r.GetString(2),r.GetString(3),r.IsDBNull(4)?null:r.GetInt32(4)):null; }
    public string? GetPasswordHash(string login) { using var c=_database.OpenConnection();using var cmd=new NpgsqlCommand("SELECT password_hash FROM users WHERE lower(username)=lower(@v) OR lower(email)=lower(@v) LIMIT 1",c);cmd.Parameters.AddWithValue("v",login);return cmd.ExecuteScalar() as string; }
    public bool UserExists(string username,string email) { using var c=_database.OpenConnection();using var cmd=new NpgsqlCommand("SELECT EXISTS(SELECT 1 FROM users WHERE lower(username)=lower(@u) OR lower(email)=lower(@e))",c);cmd.Parameters.AddWithValue("u",username);cmd.Parameters.AddWithValue("e",email);return (bool)cmd.ExecuteScalar()!; }
    public void CreateUser(string username,string email,string hash) { using var c=_database.OpenConnection();using var cmd=new NpgsqlCommand("INSERT INTO users(username,email,password_hash,role) VALUES(@u,@e,@p,'user')",c);cmd.Parameters.AddWithValue("u",username);cmd.Parameters.AddWithValue("e",email);cmd.Parameters.AddWithValue("p",hash);cmd.ExecuteNonQuery(); }
}
