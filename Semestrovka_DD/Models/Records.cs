namespace SemestrovkaDD.Models;
public sealed record Hero(int Id, string Name, string DogClass, string AbilityDescription, int AbilityCostPaws, int BaseSwords, int BaseBows, int BaseFireballs, int BaseShields, bool StartsWithKey, bool IgnoresTraps, string? ImageUrl);
public sealed record RoomCard(int Id, string Name, string CardType, int CopiesCount, int CoinsReward, int Damage, string Description);
public sealed record Quest(int Id, string Title, string QuestType, int CoinsReward, string Description);
public sealed record Potion(int Id, string Title, string BonusSymbol, int CopiesCount, string Description);
public sealed record RuleSection(int Id, string Slug, string Title, string ContentHtml, int SortOrder);
public sealed record UserAccount(int Id, string Username, string Email, string Role, int? FavoriteHeroId);
