using System;
using System.Collections.Generic;
using Client.RemoteConfig;
using Severex;
using Severex.RemoteConfig;
using Severex.Store;
using Severex.Tools;

namespace Client.Store
{
    public class IapController : ABaseIapController
    {
	    private static readonly List<SeverexBuilderProduct> _products = new List<SeverexBuilderProduct>
	    {
		    // Lives
		    new SeverexBuilderProduct(GameConstants.Products.LivesSmallPackKey, SeverexProductType.Consumable,
			    new Dictionary<SeverexIdsType, string>
			    {
				    {SeverexIdsType.GooglePlay, "com.severex.trivia.quiz.brain.puzzle.lives_small_pack"},
				    {SeverexIdsType.AppStore, "com.severex.trivia.quiz.brain.puzzle.lives_small_pack"},
			    }, 0.99f),
		    new SeverexBuilderProduct(GameConstants.Products.LivesMediumPackKey, SeverexProductType.Consumable,
			    new Dictionary<SeverexIdsType, string>
			    {
				    {SeverexIdsType.GooglePlay, "com.severex.trivia.quiz.brain.puzzle.lives_medium_pack"},
				    {SeverexIdsType.AppStore, "com.severex.trivia.quiz.brain.puzzle.lives_medium_pack"},
			    }, 2.99f),
		    new SeverexBuilderProduct(GameConstants.Products.LivesBigPackKey, SeverexProductType.Consumable,
			    new Dictionary<SeverexIdsType, string>
			    {
				    {SeverexIdsType.GooglePlay, "com.severex.trivia.quiz.brain.puzzle.lives_big_pack"},
				    {SeverexIdsType.AppStore, "com.severex.trivia.quiz.brain.puzzle.lives_big_pack"},
			    }, 4.99f),
		    // Crystals
		    new SeverexBuilderProduct(GameConstants.Products.CristalsSmallPackKey, SeverexProductType.Consumable,
			    new Dictionary<SeverexIdsType, string>
			    {
				    {SeverexIdsType.GooglePlay, "com.severex.trivia.quiz.brain.puzzle.diamonds_small_pack"},
				    {SeverexIdsType.AppStore, "com.severex.trivia.quiz.brain.puzzle.diamonds_small_pack"},
			    }, 0.99f),
		    new SeverexBuilderProduct(GameConstants.Products.CristalsMediumPackKey, SeverexProductType.Consumable,
			    new Dictionary<SeverexIdsType, string>
			    {
				    {SeverexIdsType.GooglePlay, "com.severex.trivia.quiz.brain.puzzle.diamonds_medium_pack"},
				    {SeverexIdsType.AppStore, "com.severex.trivia.quiz.brain.puzzle.diamonds_medium_pack"},
			    }, 2.99f),
		    new SeverexBuilderProduct(GameConstants.Products.CristalsBigPackKey, SeverexProductType.Consumable,
			    new Dictionary<SeverexIdsType, string>
			    {
				    {SeverexIdsType.GooglePlay, "com.severex.trivia.quiz.brain.puzzle.diamonds_big_pack"},
				    {SeverexIdsType.AppStore, "com.severex.trivia.quiz.brain.puzzle.diamonds_big_pack"},
			    }, 4.99f),
		    // Coins
		    new SeverexBuilderProduct(GameConstants.Products.CoinsSmallPackKey, SeverexProductType.Consumable,
			    new Dictionary<SeverexIdsType, string>
			    {
				    {SeverexIdsType.GooglePlay, "com.severex.trivia.quiz.brain.puzzle.coins_small_pack"},
				    {SeverexIdsType.AppStore, "com.severex.trivia.quiz.brain.puzzle.coins_small_pack"},
			    }, 0.99f),
		    new SeverexBuilderProduct(GameConstants.Products.CoinsMediumPackKey, SeverexProductType.Consumable,
			    new Dictionary<SeverexIdsType, string>
			    {
				    {SeverexIdsType.GooglePlay, "com.severex.trivia.quiz.brain.puzzle.coins_medium_pack"},
				    {SeverexIdsType.AppStore, "com.severex.trivia.quiz.brain.puzzle.coins_medium_pack"},
			    }, 2.99f),
		    new SeverexBuilderProduct(GameConstants.Products.CoinsBigPackKey, SeverexProductType.Consumable,
			    new Dictionary<SeverexIdsType, string>
			    {
				    {SeverexIdsType.GooglePlay, "com.severex.trivia.quiz.brain.puzzle.coins_big_pack"},
				    {SeverexIdsType.AppStore, "com.severex.trivia.quiz.brain.puzzle.coins_big_pack"},
			    }, 4.99f),
		    // Other
		    new SeverexBuilderProduct(GameConstants.Products.RemoveAdsKey, SeverexProductType.NonConsumable,
			    new Dictionary<SeverexIdsType, string>
			    {
				    {SeverexIdsType.GooglePlay, "com.severex.trivia.quiz.brain.puzzle.no_ads"},
				    {SeverexIdsType.AppStore, "com.severex.trivia.quiz.brain.puzzle.no_ads"},
			    }, 4.99f, severexProductFuncType: SeverexProductFuncType.NoAds),
		    new SeverexBuilderProduct(GameConstants.Products.SpecialOfferKey, SeverexProductType.NonConsumable,
			    new Dictionary<SeverexIdsType, string>
			    {
				    {SeverexIdsType.GooglePlay, "com.severex.trivia.quiz.brain.puzzle.special_offer"},
				    {SeverexIdsType.AppStore, "com.severex.trivia.quiz.brain.puzzle.special_offer"},
			    }, 4.99f, severexProductFuncType: SeverexProductFuncType.NoAds),
		    
		    new SeverexBuilderProduct(GameConstants.Products.StarterPackKey, SeverexProductType.Consumable,
			    new Dictionary<SeverexIdsType, string>
			    {
				    {SeverexIdsType.GooglePlay, "com.severex.trivia.quiz.brain.puzzle.starter_pack"},
				    {SeverexIdsType.AppStore, "com.severex.trivia.quiz.brain.puzzle.starter_pack"},
			    }, 2.99f),
		    new SeverexBuilderProduct(GameConstants.Products.ChampionPackKey, SeverexProductType.Consumable,
			    new Dictionary<SeverexIdsType, string>
			    {
				    {SeverexIdsType.GooglePlay, "com.severex.trivia.quiz.brain.puzzle.champion_pack"},
				    {SeverexIdsType.AppStore, "com.severex.trivia.quiz.brain.puzzle.champion_pack"},
			    }, 4.99f),
		    new SeverexBuilderProduct(GameConstants.Products.StarterKitKey, SeverexProductType.Consumable,
			    new Dictionary<SeverexIdsType, string>
			    {
				    {SeverexIdsType.GooglePlay, "com.severex.trivia.quiz.brain.puzzle.starter_kit"},
				    {SeverexIdsType.AppStore, "com.severex.trivia.quiz.brain.puzzle.starter_kit"},
			    }, 2.99f),
		    new SeverexBuilderProduct(GameConstants.Products.ChampionKitKey, SeverexProductType.Consumable,
			    new Dictionary<SeverexIdsType, string>
			    {
				    {SeverexIdsType.GooglePlay, "com.severex.trivia.quiz.brain.puzzle.champion_kit"},
				    {SeverexIdsType.AppStore, "com.severex.trivia.quiz.brain.puzzle.champion_kit"},
			    }, 4.99f),
		    new SeverexBuilderProduct(GameConstants.Products.CristalsBigPackOfferKey, SeverexProductType.Consumable,
			    new Dictionary<SeverexIdsType, string>
			    {
				    {SeverexIdsType.GooglePlay, "com.severex.trivia.quiz.brain.puzzle.diamonds_offer"},
				    {SeverexIdsType.AppStore, "com.severex.trivia.quiz.brain.puzzle.diamonds_offer"},
			    }, 3.99f),
		    new SeverexBuilderProduct(GameConstants.Products.CoinsBigPackOfferKey, SeverexProductType.Consumable,
			    new Dictionary<SeverexIdsType, string>
			    {
				    {SeverexIdsType.GooglePlay, "com.severex.trivia.quiz.brain.puzzle.coins_offer"},
				    {SeverexIdsType.AppStore, "com.severex.trivia.quiz.brain.puzzle.coins_offer"},
			    }, 3.99f),
		    new SeverexBuilderProduct(GameConstants.Products.LivesBigPackOfferKey, SeverexProductType.Consumable,
			    new Dictionary<SeverexIdsType, string>
			    {
				    {SeverexIdsType.GooglePlay, "com.severex.trivia.quiz.brain.puzzle.lives_offer"},
				    {SeverexIdsType.AppStore, "com.severex.trivia.quiz.brain.puzzle.lives_offer"},
			    }, 3.99f),
		    new SeverexBuilderProduct(GameConstants.Products.RemoveAdsOfferKey, SeverexProductType.NonConsumable,
			    new Dictionary<SeverexIdsType, string>
			    {
				    {SeverexIdsType.GooglePlay, "com.severex.trivia.quiz.brain.puzzle.remove_ads_offer"},
				    {SeverexIdsType.AppStore, "com.severex.trivia.quiz.brain.puzzle.remove_ads_offer"},
			    }, 3.99f, severexProductFuncType: SeverexProductFuncType.NoAds),
		    new SeverexBuilderProduct(GameConstants.Products.UnlimPackKey, SeverexProductType.Consumable,
			    new Dictionary<SeverexIdsType, string>
			    {
				    {SeverexIdsType.GooglePlay, "com.severex.trivia.quiz.brain.puzzle.unlim_day_lives"},
				    {SeverexIdsType.AppStore, "com.severex.trivia.quiz.brain.puzzle.unlim_day_lives"},
			    }, 0.99f),
		    
	    };

	    public IapController(IIapPlatform platform) : base(platform, _products) { }

	    protected override void OnSuccessPurchaseCustomProduct(SeverexProduct product)
	    {
		    DDebug.Log(product.ProductDefinition.id);
		    switch (product.ProductDefinition.id)
		    {
			    case GameConstants.Products.LivesSmallPackKey:
				    LivesController.Instance.Add(GameConstants.Products.LivesSmallPackCount);
				    break;
			    case GameConstants.Products.LivesMediumPackKey:
				    LivesController.Instance.Add(GameConstants.Products.LivesMediumPackCount);
				    break;
			    case GameConstants.Products.LivesBigPackKey:
			    case GameConstants.Products.LivesBigPackOfferKey:
				    LivesController.Instance.Add(GameConstants.Products.LivesBigPackCount);
				    break;
			    case GameConstants.Products.CristalsSmallPackKey:
				    ShopContainer.Instance.AddCurrencyCount(CurrencyType.Crystals, GameConstants.Products.CristalsSmallPackCount);
				    break;
			    case GameConstants.Products.CristalsMediumPackKey:
				    ShopContainer.Instance.AddCurrencyCount(CurrencyType.Crystals, GameConstants.Products.CristalsMediumPackCount);
				    break;
			    case GameConstants.Products.CristalsBigPackKey:
			    case GameConstants.Products.CristalsBigPackOfferKey:
				    ShopContainer.Instance.AddCurrencyCount(CurrencyType.Crystals, GameConstants.Products.CristalsBigPackCount);
				    break;
			    case GameConstants.Products.StarterKitKey:
				    ShopContainer.Instance.AddCurrencyCount(CurrencyType.Crystals, GameConstants.Products.CristalsStarterKitCount);
				    ShopContainer.Instance.AddCurrencyCount(CurrencyType.Life, GameConstants.Products.LivesStarterKitCount);
				    break;
			    case GameConstants.Products.ChampionKitKey:
				    ShopContainer.Instance.AddCurrencyCount(CurrencyType.Crystals, GameConstants.Products.CristalsChampionKitCount);
				    ShopContainer.Instance.AddCurrencyCount(CurrencyType.Life, GameConstants.Products.LivesChampionKitCount);
				    break;
			    case GameConstants.Products.UnlimPackKey:
				    var time = (int)(DateTime.Today.AddDays(1) - DateTime.Now).TotalMinutes;
				    LivesController.Instance.ActivateUnlimited(time, false);
				    break;
			    case GameConstants.Products.SpecialOfferKey:
				    if (CurrentPurchaseProcess == PurchaseResultType.purchase_process)
				    {
					    LivesController.Instance.Add(RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.special_offer_lives_count));
					    ShopContainer.Instance.AddCurrencyCount(CurrencyType.Crystals,
						    RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.special_offer_crystals_count));
				    }
				    break;
		    }
	    }
    }
}