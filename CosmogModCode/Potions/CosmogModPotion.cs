using BaseLib.Abstracts;
using BaseLib.Utils;
using CosmogMod.CosmogModCode.Character;

namespace CosmogMod.CosmogModCode.Potions;

[Pool(typeof(CosmogModPotionPool))]
public abstract class CosmogModPotion : CustomPotionModel;