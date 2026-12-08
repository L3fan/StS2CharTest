using Godot;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.UI;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Helpers.Models;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using TheSpawn.Cards;
using TheSpawn.Code.Character;

namespace TheSpawn.CustomNodes;

public static class NCardRageCostVisuals
{
    public static void UpdateRageCostVisuals(NCard cardNode, PileType pileType, bool pretendCardCanBePlayed)
    {
        MegaLabel rageLabel = RageResource.rageCostLabel.Get(cardNode);
        TextureRect rageIcon = RageResource.rageCostIcon.Get(cardNode);

        if (!cardNode.Model.GetType().IsSubclassOf(typeof(SpawnCard)))
        {
            rageIcon.Visible = false;
            return;
        }
        
        SpawnCard spawnCard = cardNode.Model as SpawnCard;
        
        if (cardNode.Visibility != ModelVisibility.Visible)
        {
            rageLabel.SetTextAutoSize(string.Empty);
            rageIcon.Visible = false;
            rageLabel.AddThemeColorOverride(ThemeConstants.Label.FontColor, StsColors.cream);
            rageLabel.AddThemeColorOverride(ThemeConstants.Label.FontOutlineColor, cardNode.Model.Pool.EnergyOutlineColor);
        }
        else
        {
            if (spawnCard.HasRageCostX)
            {
                if(spawnCard.IsEnergyCostX())
                    rageLabel.SetTextAutoSize("Y");
                else
                    rageLabel.SetTextAutoSize("X");
                rageIcon.Visible = true;
            }
            else
            {
                rageLabel.SetTextAutoSize(spawnCard.GetRageCostWithModifiers().ToString());
                rageIcon.Visible = spawnCard.GetRageCostWithModifiers() >= 0;
            }

            UpdateRageCostColor(cardNode, pileType, pretendCardCanBePlayed);
        }
    }

    private static void UpdateRageCostColor(NCard cardNode, PileType pileType, bool pretendCardCanBePlayed)
    {
        SpawnCard spawnCard = cardNode.Model as SpawnCard;
        
        MegaLabel rageLabel = RageResource.rageCostLabel.Get(cardNode);
        Color color1 = StsColors.cream;
        Color color2 = new ("b60020");
        if (!spawnCard.HasRageCostX && spawnCard.WasRageCostJustUpgraded)
        {
            color1 = StsColors.green;
            color2 = StsColors.energyGreenOutline;
        }
        else if (pileType == PileType.Hand)
        {
            CardCostColor rageCostColor = GetRageCostColor(cardNode.Model, cardNode.Model.CombatState);
            color1 = GetCostTextColorInHand(rageCostColor, pretendCardCanBePlayed, color1);
            color2 = GetCostOutlineColorInHand(rageCostColor, pretendCardCanBePlayed, color2);
        }
        rageLabel.AddThemeColorOverride(ThemeConstants.Label.FontColor, color1);
        rageLabel.AddThemeColorOverride(ThemeConstants.Label.FontOutlineColor, color2);
    }

    private static Color GetCostTextColorInHand(CardCostColor costColor, bool pretendCardCanBePlayed, Color defaultColor)
    {
        switch (costColor)
        {
            case CardCostColor.Unmodified:
                return defaultColor;
            case CardCostColor.Increased:
                return StsColors.energyBlue;
            case CardCostColor.Decreased:
                return StsColors.green;
            case CardCostColor.InsufficientResources:
                return pretendCardCanBePlayed ? defaultColor : StsColors.red;
            default:
                throw new ArgumentOutOfRangeException(nameof (costColor), (object) costColor, (string) null);
        }
    }
    
    private static Color GetCostOutlineColorInHand(CardCostColor costColor, bool pretendCardCanBePlayed, Color defaultColor)
    {
        switch (costColor)
        {
            case CardCostColor.Unmodified:
                return defaultColor;
            case CardCostColor.Increased:
                return StsColors.energyBlueOutline;
            case CardCostColor.Decreased:
                return StsColors.energyGreenOutline;
            case CardCostColor.InsufficientResources:
                return pretendCardCanBePlayed ? defaultColor : StsColors.unplayableEnergyCostOutline;
            default:
                throw new ArgumentOutOfRangeException(nameof (costColor), (object) costColor, (string) null);
        }
    }

    private static bool TryModifyRageCostWithHooks(
        CardModel card,
        ICombatState state,
        out Decimal hookModifiedCost)
    {
        hookModifiedCost = 0;
        if (!card.GetType().IsSubclassOf(typeof(SpawnCard)))
            return false;
        SpawnCard spawnCard = card as SpawnCard;
        hookModifiedCost = (Decimal) spawnCard.BaseRageCost;
        bool flag = false;
        foreach (AbstractModel iterateHookListener in state.IterateHookListeners())
        {
            if (!iterateHookListener.GetType().IsSubclassOf(typeof(SpawnCard)))
                continue;
            SpawnCard spawnModel = iterateHookListener as SpawnCard;
            flag |= spawnModel.TryModifyRageCost(card, hookModifiedCost, out hookModifiedCost);
        }

        return flag;
    }
    
    
    public static CardCostColor GetRageCostColor(CardModel card, ICombatState state)
    {
        if (!card.GetType().IsSubclassOf(typeof(SpawnCard)))
            return CardCostColor.Unmodified;
        SpawnCard spawnCard = card as SpawnCard;
        if (state == null)
            return CardCostColor.Unmodified;
        if (spawnCard.HasRageCostX)
            return CardCostColor.Unmodified;
        UnplayableReason reason;
        if (!card.CanPlay(out reason, out AbstractModel _) && reason.HasFlag((Enum) NRageCounter.NotEnoughRage))
            return CardCostColor.InsufficientResources;
        Decimal hookModifiedCost;
        if (TryModifyRageCostWithHooks(spawnCard, state, out hookModifiedCost))
            return GetColorForHookModifiedCost(hookModifiedCost, spawnCard.BaseRageCost);
        return spawnCard.TemporaryRageCost != null ? GetColorForLocalCost(spawnCard.TemporaryRageCost.Cost, spawnCard.BaseRageCost) : CardCostColor.Unmodified;
    }
    

    private static CardCostColor GetColorForHookModifiedCost(Decimal hookModifiedCost, int baseCost)
    {
        if (hookModifiedCost > (Decimal) baseCost)
            return CardCostColor.Increased;
        return hookModifiedCost < (Decimal) baseCost ? CardCostColor.Decreased : CardCostColor.Unmodified;
    }
    

    private static CardCostColor GetColorForLocalCost(int localCost, int baseCost)
    {
        if (localCost > baseCost)
            return CardCostColor.Increased;
        return localCost < baseCost ? CardCostColor.Decreased : CardCostColor.Unmodified;
    }
}