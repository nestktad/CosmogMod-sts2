using BaseLib.Abstracts;
using CosmogMod.CosmogModCode.Extensions;
using Godot;

namespace CosmogMod.CosmogModCode.Character;

public class CosmogModPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => CosmogMod.Color;
    

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}