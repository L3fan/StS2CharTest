using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Patches.Localization;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Potions;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.TestSupport;
using TheSpawn.Code.Character;

namespace TheSpawn.Cards.Common;

[Pool(typeof(SpawnCardPool))]
public class MakeThemSweat() : SpawnCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<VulnerablePower>(1m), new RepeatVar(3)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VulnerablePower>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        MakeThemSweat cardSource = this;
        Vector2 lastPos = Vector2.Zero;
        for (int i = 0; i < cardSource.DynamicVars.Repeat.IntValue; ++i)
        {
            Creature enemy = cardSource.Owner.RunState.Rng.CombatTargets.NextItem<Creature>((IEnumerable<Creature>) cardSource.CombatState.HittableEnemies);
            if (enemy != null)
            {
                /*if (TestMode.IsOff)
                {
                    if (i == 0)
                        lastPos = NCombatRoom.Instance.GetCreatureNode(cardSource.Owner.Creature).VfxSpawnPosition;
                    NCreature targetNode = NCombatRoom.Instance.GetCreatureNode(enemy);
                    if (targetNode != null)
                    {
                        NCombatRoom.Instance.CombatVfxContainer.AddChildSafely((Node) NItemThrowVfx.Create(lastPos, targetNode.GetBottomOfHitbox(), ModelDb.Potion<PoisonPotion>().Image));
                        lastPos = targetNode.VfxSpawnPosition;
                        await Cmd.Wait(0.5f);
                        NCombatRoom.Instance.CombatVfxContainer.AddChildSafely((Node) NSplashVfx.Create(targetNode.VfxSpawnPosition, cardSource._vfxTint));
                        NCombatRoom.Instance.CombatVfxContainer.AddChildSafely((Node) NLiquidOverlayVfx.Create(enemy, cardSource._vfxTint));
                        NCombatRoom.Instance.CombatVfxContainer.AddChildSafely((Node) NGaseousImpactVfx.Create(targetNode.VfxSpawnPosition, cardSource._vfxTint));
                    }
                    targetNode = (NCreature) null;
                }*/
                await PowerCmd.Apply<VulnerablePower>(choiceContext, enemy, cardSource.DynamicVars.Vulnerable.BaseValue, cardSource.Owner.Creature, (CardModel) cardSource);
            }
            enemy = (Creature) null;
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Repeat"].UpgradeValueBy(1m);
    }
}