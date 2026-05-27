using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using Vikala.VikalaCode.Cards;

namespace Vikala.VikalaCode.Character;

public static class Dreaming
{
    private static readonly Queue<CardModel> DreamPile = [];

    public static CardModel GetDream(Player player)
    {
        if (DreamPile.Count <= 2) RefillDreamPile(player);
        return DreamPile.Dequeue();
    }

    private static void RefillDreamPile(Player player)
    {
        var dreamPool = player.Character.CardPool.AllCards.Where(card => card.Tags.Contains(VikalaCard.Dream));
        var dreams = CardFactory.GetDistinctForCombat(player, dreamPool, 8, player.RunState.Rng.CombatCardGeneration);
        foreach (var dream in dreams)
        {
            DreamPile.Enqueue(dream);
        }
    }

    public static void ResetDreamPile(Player player)
    {
        DreamPile.Clear();
        RefillDreamPile(player);
    }
}