using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Client;
using Client.RemoteConfig;
using DG.Tweening;
using RoadMap;
using Severex.Localizations;
using Severex.Notifications;
using Severex.RemoteConfig;
using Severex.Session;
using Severex.Tools;
using Severex.Tools.Extensions;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using Random = UnityEngine.Random;

public class LocalNotificationManager : IInitializable
{
    private static bool _isPlaningNotificationInProgress;
    private static bool _isPlaningNotificationCompleted;
    private static Tween _planingNotifications;

    private static readonly List<NotificationInfo> _notifiactionsPlan = new List<NotificationInfo>();
    private static readonly HashSet<int> REPEAT_IDS = new HashSet<int>();
    
    private const int PLANING_TIMEOUT_NEW_SESSION = 5;
    private const int RANDOM_INTERVAL_FOR_NOTIFICATION = 15;
    
    private Coroutine _planingCoroutine;

    private int LastFirstIndex
    {
        get => PlayerPrefs.GetInt("last_first_index", -1);
        set
        {
            PlayerPrefs.SetInt("last_first_index", value);
            PlayerPrefs.Save();
        }
    }

    private int LastCountNotificationsFirstDay
    {
        get => PlayerPrefs.GetInt("last_count_notifications", -1);
        set
        {
            PlayerPrefs.SetInt("last_count_notifications", value);
            PlayerPrefs.Save();
        }
    }

    private DateTime LastFirstNotificationDate
    {
        get => PlayerPrefsExtensions.GetDate("count_notifications_first_days");
        set
        {
            PlayerPrefsExtensions.SetDate("count_notifications_first_days", value);
            PlayerPrefs.Save();
        }
    }

    public void Initialize()
    {
        ApplicationPauseExecute.OnApplicationPauseEvent += OnAppPause;
        ApplicationPauseExecute.OnApplicationUnpauseEvent += OnAppUnpause;
        
        ClearDisplayedNotifications();
        CancelAll();

        SessionManager.OnNewSession += OnNewSession;
        OnNewSession();
    }

    private void OnAppPause()
    {
        _planingNotifications?.Kill();

        _isPlaningNotificationInProgress = false;

        CreateLifeRestoreNotification();
        CreateCoinRestoreNotification();
        CreateBonusGiftNotification();
    }

    private void OnAppUnpause()
    {
        ClearDisplayedNotifications();
        CancelNotifications((int) NotificationId.LifeRestore);

        if (!_isPlaningNotificationCompleted) OnNewSession();
    }

    private void OnNewSession()
    {
        if (_isPlaningNotificationInProgress) return;

        void Notify()
        {
            CreateNotificationsOnNewSession();

            _isPlaningNotificationCompleted = true;
            _isPlaningNotificationInProgress = false;
        }

        _isPlaningNotificationInProgress = true;
        _isPlaningNotificationCompleted = false;
        _planingNotifications?.Kill();
        _planingNotifications = DOTween.Sequence()
            .AppendInterval(PLANING_TIMEOUT_NEW_SESSION)
            .AppendCallback(Notify);
    }

    private void ClearDisplayedNotifications()
    {
        if (_planingCoroutine != null) CoroutineManager.StopCoroutineStatic(_planingCoroutine);

        NotificationsManager.Instance.ClearAll();
    }

    private void CreateNotificationsOnNewSession()
    {
        _notifiactionsPlan.Clear();

        void PlanDaily(DateTime dateTime, NotificationId notificationId, int i, NotificationLocalize localize)
        {
            var data = new NotificationInfo()
            {
                Date = dateTime.Date,
                Time = dateTime,
                NotificationId = notificationId,
                Id = (int) notificationId + i,
                Notification = new Notification()
                {
                    Id = (int) notificationId + i,
                    Title = localize.Title,
                    Message = localize.Body,
                    TargetTime = dateTime,
                    Data = new Dictionary<string, string>()
                    {
                        {"key", localize.Key},
                        {"notification_time", dateTime.ToString("u")}
                    }
                },
            };
            _notifiactionsPlan.Add(data);
        }

        var nowTime = DateTime.Now;
        var morningThreshold = new DateTime(nowTime.Year, nowTime.Month, nowTime.Day,
            10, 30, 0, DateTimeKind.Local);
        morningThreshold = morningThreshold.AddMinutes(-RANDOM_INTERVAL_FOR_NOTIFICATION);
        var eveningThreshold = new DateTime(nowTime.Year, nowTime.Month, nowTime.Day,
            20, 0, 0, DateTimeKind.Local);
        eveningThreshold = eveningThreshold.AddMinutes(-RANDOM_INTERVAL_FOR_NOTIFICATION);


        var currentIndex =
            GetCurrentStartIndex(LastFirstNotificationDate, LastFirstIndex, LastCountNotificationsFirstDay); //startIndexForPlanning
        var currentId = 0;

        var flagSaveFirstDay = false;
        //planning today
        if (nowTime < morningThreshold)
        {
            var rnd = Random.Range(-RANDOM_INTERVAL_FOR_NOTIFICATION, RANDOM_INTERVAL_FOR_NOTIFICATION + 1);
            var time = new DateTime(nowTime.Year, nowTime.Month, nowTime.Day, 10, 30, 0, DateTimeKind.Local);
            time = time.AddMinutes(-rnd);
            LastFirstIndex = currentIndex;
            LastFirstNotificationDate = time;
            LastCountNotificationsFirstDay = 2;
            flagSaveFirstDay = true;
            PlanDaily(time, NotificationId.Daily, currentId++, GetNotificationByIndex(currentIndex++));

            rnd = Random.Range(-RANDOM_INTERVAL_FOR_NOTIFICATION, RANDOM_INTERVAL_FOR_NOTIFICATION + 1);
            time = new DateTime(nowTime.Year, nowTime.Month, nowTime.Day, 20, 0, 0, DateTimeKind.Local);
            time = time.AddMinutes(-rnd);
            PlanDaily(time, NotificationId.Daily, currentId++, GetNotificationByIndex(currentIndex++));
        }
        else if (nowTime > morningThreshold && nowTime < eveningThreshold)
        {
            var rnd = Random.Range(-RANDOM_INTERVAL_FOR_NOTIFICATION, RANDOM_INTERVAL_FOR_NOTIFICATION + 1);
            var time = new DateTime(nowTime.Year, nowTime.Month, nowTime.Day, 20, 0, 0, DateTimeKind.Local);
            time = time.AddMinutes(-rnd);
            LastFirstIndex = currentIndex;
            LastFirstNotificationDate = time;
            LastCountNotificationsFirstDay = 1;
            flagSaveFirstDay = true;
            PlanDaily(time, NotificationId.Daily, currentId++, GetNotificationByIndex(currentIndex++));
        }

        //planning next days -> tomorrow 2 and 13 days 3
        for (var i = 1; i < 15; i++)
        {
            if (i == 1) //tomorrow
            {
                var rnd = Random.Range(-RANDOM_INTERVAL_FOR_NOTIFICATION, RANDOM_INTERVAL_FOR_NOTIFICATION + 1);
                var time = new DateTime(nowTime.Year, nowTime.Month, nowTime.Day, 10, 30, 0, DateTimeKind.Local);
                time = time.AddMinutes(-rnd);
                time = time.AddDays(i);
                if (!flagSaveFirstDay)
                {
                    LastFirstIndex = currentIndex;
                    LastFirstNotificationDate = time;
                    LastCountNotificationsFirstDay = 3;
                    flagSaveFirstDay = true;
                }
                PlanDaily(time, NotificationId.Daily, currentId++, GetNotificationByIndex(currentIndex++));

                rnd = Random.Range(-RANDOM_INTERVAL_FOR_NOTIFICATION, RANDOM_INTERVAL_FOR_NOTIFICATION + 1);
                time = new DateTime(nowTime.Year, nowTime.Month, nowTime.Day, 20, 0, 0, DateTimeKind.Local);
                time = time.AddMinutes(-rnd);
                time = time.AddDays(i);
                PlanDaily(time, NotificationId.Daily, currentId++, GetNotificationByIndex(currentIndex++));
            }
            else //day after tomorrow
            {
                var rnd = Random.Range(-RANDOM_INTERVAL_FOR_NOTIFICATION, RANDOM_INTERVAL_FOR_NOTIFICATION + 1);
                var time = new DateTime(nowTime.Year, nowTime.Month, nowTime.Day, 10, 30, 0, DateTimeKind.Local);
                time = time.AddMinutes(-rnd);
                time = time.AddDays(i);
                PlanDaily(time, NotificationId.Daily, currentId++, GetNotificationByIndex(currentIndex++));

                rnd = Random.Range(-RANDOM_INTERVAL_FOR_NOTIFICATION, RANDOM_INTERVAL_FOR_NOTIFICATION + 1);
                time = new DateTime(nowTime.Year, nowTime.Month, nowTime.Day, 15, 0, 0, DateTimeKind.Local);
                time = time.AddMinutes(-rnd);
                time = time.AddDays(i);
                PlanDaily(time, NotificationId.Daily, currentId++, GetNotificationByIndex(currentIndex++));

                rnd = Random.Range(-RANDOM_INTERVAL_FOR_NOTIFICATION, RANDOM_INTERVAL_FOR_NOTIFICATION + 1);
                time = new DateTime(nowTime.Year, nowTime.Month, nowTime.Day, 20, 0, 0, DateTimeKind.Local);
                time = time.AddMinutes(-rnd);
                time = time.AddDays(i);
                PlanDaily(time, NotificationId.Daily, currentId++, GetNotificationByIndex(currentIndex++));
            }
        }

        
        //planning unlim
        var date = RemoteConfigManager<RemoteKey>.GetString(RemoteKey.date_unlim_started);
        var success = DateTime.TryParse(date, out var dateTimeUnlim);
        if (success)
        {
            var rndInterval = Random.Range(-5, 6); //+- 5 min
            var dateTime = new DateTime(dateTimeUnlim.Year, dateTimeUnlim.Month, dateTimeUnlim.Day, 12, 0 , 0,DateTimeKind.Local);
            dateTime = dateTime.AddMinutes(rndInterval);
            
            var localize = LocalizationManager.GetNotification("notification_unlim");
            var data = new NotificationInfo()
            {
               
                Date = dateTime.Date,
                Time = dateTime,
                NotificationId = NotificationId.UnlimDay,
                Id = (int) NotificationId.UnlimDay,
                Notification = new Notification()
                {
                    Id = (int) NotificationId.UnlimDay,
                    Title = localize.Title,
                    Message = localize.Body,
                    TargetTime = dateTime,
                },
            };
            InternalCreateNotification(data);
        }
        
        
        _planingCoroutine =
            CoroutineManager.StartCoroutineStatic(InternalCreateNotificationsCoroutine(_notifiactionsPlan));
    }


    private void CreateLifeRestoreNotification()
    {
        CancelNotifications((int) NotificationId.LifeRestore);

        var liveEndRestore = AppData.LivesEndRestore;
        if (liveEndRestore == DateTime.MinValue) return;

        var dateTime = liveEndRestore + new TimeSpan(2, 0, 0);
        if (dateTime.Hour >= 9 && dateTime.Hour < 22)
        {
            var localize = LocalizationManager.GetNotification("notification_life_restore");
            var data = new NotificationInfo()
            {
                Date = dateTime.Date,
                Time = dateTime,
                NotificationId = NotificationId.LifeRestore,
                Id = (int) NotificationId.LifeRestore,
                Notification = new Notification()
                {
                    Id = (int) NotificationId.LifeRestore,
                    Title = localize.Title,
                    Message = localize.Body,
                    TargetTime = dateTime,
                },
            };

            InternalCreateNotification(data);
        }
    }
    
    private void CreateCoinRestoreNotification()
    {
        CancelNotifications((int) NotificationId.CoinRestore);

        var liveEndRestore = AppData.CoinsEndRestore;
        if (liveEndRestore == DateTime.MinValue) return;

        var dateTime = liveEndRestore + new TimeSpan(3, 0, 0);
        if (dateTime.Hour >= 9 && dateTime.Hour < 22)
        {
            var localize = LocalizationManager.GetNotification("notification_coin_restore");
            var data = new NotificationInfo()
            {
                Date = dateTime.Date,
                Time = dateTime,
                NotificationId = NotificationId.CoinRestore,
                Id = (int) NotificationId.CoinRestore,
                Notification = new Notification()
                {
                    Id = (int) NotificationId.CoinRestore,
                    Title = localize.Title,
                    Message = localize.Body,
                    TargetTime = dateTime,
                },
            };

            InternalCreateNotification(data);
        }
    }
    
    private void CreateBonusGiftNotification()
    {
        if (!RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.bonus_gift_enabled)) return;
        CancelNotifications((int) NotificationId.BonusGift);

        var lastWatchTime = RewardsAfterShopLogic.LastWatchedTime;
        var todayCount = RewardsAfterShopLogic.CountRewardsForToday;

        if (todayCount == 0) return;

        if (DateTime.Now > lastWatchTime.AddHours(1)) return;
        var dateTime = lastWatchTime.AddHours(1);

        if (dateTime.Hour >= 9 && dateTime.Hour < 22)
        {
            var localize = LocalizationManager.GetNotification("notification_bonus_gift");
            var data = new NotificationInfo()
            {
                Date = dateTime.Date,
                Time = dateTime,
                NotificationId = NotificationId.CoinRestore,
                Id = (int) NotificationId.CoinRestore,
                Notification = new Notification()
                {
                    Id = (int) NotificationId.CoinRestore,
                    Title = localize.Title,
                    Message = localize.Body,
                    TargetTime = dateTime,
                },
            };

            InternalCreateNotification(data);
        }
    }

    private NotificationLocalize GetNotificationByIndex(int index)
    {
        index %= 4;
        return LocalizationManager.GetNotification($"notification_{index}");
    }

    private int GetCurrentStartIndex(DateTime lastFirsNotification, int lastStartIndex,
        int countInFirstDays) // first notification in last planing daily notifications
    {
        if (lastStartIndex == -1) return 0;

        var nowTime = DateTime.Now;
        if (lastFirsNotification > nowTime) return lastStartIndex;

        var morningThreshold = new DateTime(nowTime.Year, nowTime.Month, nowTime.Day,
            10, 30, 0, DateTimeKind.Local);
        morningThreshold = morningThreshold.AddMinutes(-RANDOM_INTERVAL_FOR_NOTIFICATION);

        var afternoonThreshold = new DateTime(nowTime.Year, nowTime.Month, nowTime.Day,
            15, 0, 0, DateTimeKind.Local);
        afternoonThreshold = afternoonThreshold.AddMinutes(-RANDOM_INTERVAL_FOR_NOTIFICATION);

        var eveningThreshold = new DateTime(nowTime.Year, nowTime.Month, nowTime.Day,
            20, 0, 0, DateTimeKind.Local);
        eveningThreshold = eveningThreshold.AddMinutes(-RANDOM_INTERVAL_FOR_NOTIFICATION);

        var lastStartDate =
            new DateTime(lastFirsNotification.Year, lastFirsNotification.Month, lastFirsNotification.Day);
        var todayStartDate = new DateTime(nowTime.Year, nowTime.Month, nowTime.Day);
        if (lastStartDate == todayStartDate)
        {
            var count = 0;
            if (nowTime > morningThreshold) count++;
            if (nowTime > eveningThreshold) count++;
            count = Math.Min(countInFirstDays, count);
            return (count + lastStartIndex) % 4;
        }
        else
        {
            //skip first day
            var count = countInFirstDays;

            //skip second day
            lastStartDate = lastStartDate.AddDays(1);
            if (nowTime > morningThreshold) count++;
            if (nowTime > eveningThreshold) count++;
            if (lastStartDate == todayStartDate) return (count + lastStartIndex) % 4;

            while (lastStartDate == todayStartDate)
            {
                lastStartDate = lastStartDate.AddDays(1);
                if (nowTime > morningThreshold) count++;
                if (nowTime > afternoonThreshold) count++;
                if (nowTime > eveningThreshold) count++;
            }

            return (count + lastStartIndex) % 4;
        }
    }
    
    private void CancelNotifications(params int[] ids)
    {
        for (var i = 0; i < ids.Length; i++)
        {
            NotificationsManager.Instance.CancelID(ids[i], IsRepeatById(ids[i]));
        }
    }

    private void CancelAll()
    {
        for (var i = 0; i < 43; i++) // 2 today + 2 tomorrow + 13*3 next days = 43
        {
            CancelNotifications((int) (NotificationId.Daily + i));
        }

        CancelNotifications((int) NotificationId.LifeRestore);
        CancelNotifications((int) NotificationId.CoinRestore);
        CancelNotifications((int) NotificationId.UnlimDay);
    }

    private IEnumerator InternalCreateNotificationsCoroutine(List<NotificationInfo> notifications)
    {
        var nowTime = DateTime.Now;
        var innerNotifications = notifications.Where(notificationData =>
            notificationData.Time >= nowTime).ToList();

        for (var i = 0; i < innerNotifications.Count; i++)
        {
            InternalCreateNotification(innerNotifications[i]);
            yield return null;
        }
    }

    private void InternalCreateNotification(NotificationInfo notification)
    {
#if FAST_NOTIFY
        double delta = (notification.Notification.TargetTime - DateTime.Now).TotalSeconds;
        if (delta > 10)
        {
            notification.Notification.TargetTime = DateTime.Now.AddSeconds(delta / 1440);
        }

        if (notification.Notification.RepeatIntervalType.HasValue)
        {
            notification.Notification.RepeatIntervalType = Notification.EnumTimeType.Minutes;
            notification.Notification.RepeatInterval = 1;
        }
#endif

        CancelNotifications(notification.Id);
        NotificationsManager.Instance.SendNotification(notification.Notification);
        DDebug.Log(notification);
    }

    private bool IsRepeatById(int id) => REPEAT_IDS.Contains(id);

    private class NotificationInfo
    {
        public int Id;
        public NotificationId NotificationId;
        public DateTime Time;
        public DateTime Date;
        public Notification Notification;

        public override string ToString() => Notification.ToString();
    }

    public enum NotificationId
    {
        Daily = 400,
        LifeRestore = 500,
        CoinRestore = 501,
        UnlimDay = 502,
        JourneyEnd = 503,
        BonusGift = 504
        
    }
}