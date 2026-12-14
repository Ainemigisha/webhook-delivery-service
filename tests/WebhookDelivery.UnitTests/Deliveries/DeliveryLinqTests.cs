using WebhookDelivery.Domain.Deliveries;

namespace WebhookDelivery.UnitTests.Deliveries;

public class DeliveryLinqTests
{
    private static readonly Guid SmsService = Guid.NewGuid();
    private static readonly Guid MobileApp = Guid.NewGuid();
    private static readonly Guid Accounting = Guid.NewGuid();

    private readonly List<Delivery> _deliveries;

    public DeliveryLinqTests()
    {
        _deliveries =
         [
            Succeeded(SmsService),
            Succeeded(MobileApp),
            Succeeded(Accounting),
            Succeeded(SmsService),
            Failed(SmsService, times: 2),
            Failed(MobileApp, times: 1),
            Failed(SmsService, times: 3),
            DeadLettered(Accounting),
            Pending(MobileApp),
            Pending(Accounting)
         ];
    }


    [Fact]
    public void SampleData_HasTenDeliveries()
    {
        Assert.Equal(10, _deliveries.Count);
    }

    [Fact]
    public void SampleData_Where_FailedStatus_ReturnsOnlyFailedDeliveries()
    {
        var failed = _deliveries.Where(d => d.Status == DeliveryStatus.Failed).ToList();
        foreach (var delivery in failed)
        {
            Assert.Equal(DeliveryStatus.Failed, delivery.Status);
        }

        Assert.Equal(3, failed.Count);
    }

    [Fact]
    public void SampleData_Where_SmsService_ReturnsAllSmsDeliveries()
    {
        Assert.Equal(4, _deliveries.Where(d => d.SubscriptionId == SmsService).ToList().Count);
    }

    [Fact]
    public void SampleData_Where_FailedForSmsService_ReturnsBoth()
    {
        Assert.Equal(2, _deliveries.Where(d => d.SubscriptionId == SmsService && d.Status == DeliveryStatus.Failed).ToList().Count);
    }


    [Fact]
    public void Select_FailedDeliveries_ReturnsTheirIds()
    {
        var failedIds = _deliveries
            .Where(d => d.Status == DeliveryStatus.Failed)
            .Select(d => d.Id)
            .ToList();

        Assert.Equal(3, failedIds.Count);
        Assert.Contains(_deliveries[5].Id, failedIds);
    }

    [Fact]
    public void Select_AttemptCounts_SumToTotalAttempts()
    {
        var attemptCount = _deliveries
            .Select(d => d.AttemptCount)
            .Sum();

        Assert.Equal(15, attemptCount);
    }

    [Fact]
    public void Select_ToSummaryText_DescribesEachDelivery()
    {
        var texts = _deliveries
            .Select(d => $"{d.Status} after {d.AttemptCount} attempts")
            .ToList();

        Assert.Equal(10, texts.Count);
        Assert.Contains("DeadLettered after 5 attempts", texts);
    }


    [Fact]
    public void OrderByDescending_Take3_ReturnsMostAttempted()
    {
        var results = _deliveries
            .OrderByDescending(d => d.AttemptCount)
            .Take(3)
            .Select(d => d.AttemptCount);

        Assert.Equal(new[] { 5, 3, 2 }, results);
    }

    [Fact]
    public void OrderBy_First_IsPendingDelivery()
    {
        var result = _deliveries
            .OrderBy(d => d.AttemptCount)
            .Select(d => d.Status)
            .First();

        Assert.Equal(DeliveryStatus.Pending, result);
    }

    [Fact]
    public void SkipTake_SecondPageOfFour_ReturnsCorrectAttempts()
    {
        var result = _deliveries
            .OrderByDescending(d => d.AttemptCount)
            .Skip(4)
            .Take(4)
            .Select(d => d.AttemptCount);

        Assert.Equal(new[] { 1, 1, 1, 1 }, result);
    }

    [Fact]
    public void GroupBy_Status_CountsEachStatus()
    {
        var results = _deliveries
            .GroupBy(d => d.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToList();

        Assert.Equal(4, results.Count);

        var succeededSummary = results
            .First(g => g.Status == DeliveryStatus.Succeeded);

        Assert.Equal(4, succeededSummary.Count);
    }

    [Fact]
    public void GroupBy_Receiver_SumsAttemptsPerReceiver()
    {
        var result = _deliveries
            .GroupBy(d => d.SubscriptionId)
            .Select(g => new { Receiver = g.Key, TotalAttempts = g.Sum(d => d.AttemptCount) })
            .First(s => s.Receiver == SmsService);

        Assert.Equal(7, result.TotalAttempts);

    }

    [Fact]
    public void GroupBy_Receiver_FindsReceiverWithMostAttempts()
    {
        var result = _deliveries
            .GroupBy(d => d.SubscriptionId)
            .OrderByDescending(g => g.Sum(d => d.AttemptCount))
            .First();

        Assert.Equal(SmsService, result.Key);

    }

    [Fact]
    public void Any_DeadLettered_IsTrue()
    {
        var result = _deliveries
            .Any(d => d.Status == DeliveryStatus.DeadLettered);

        Assert.True(result);

    }

    [Fact]
    public void All_Checks_OnSampleData()
    {
        var deliveriesSucceeded = _deliveries
            .All(d => d.Status == DeliveryStatus.Succeeded);

        var notMoreThanMaxAttempCount = _deliveries.All(d => d.AttemptCount <= Delivery.MaxAttempts);

        Assert.False(deliveriesSucceeded);
        Assert.True(notMoreThanMaxAttempCount);

    }

    [Fact]
    public void AnyAndAll_OnEmptyList_BehaveDifferently()
    {
        var emptyDeliveries = new List<Delivery>();

        var emptyAny = emptyDeliveries.Any(d => d.Status == DeliveryStatus.Succeeded);
        var emptyAll = emptyDeliveries.All(d => d.Status == DeliveryStatus.Succeeded);


        Assert.False(emptyAny);
        Assert.True(emptyAll);
        Assert.False(emptyAny && emptyAll);

    }


    [Fact]
    public void ToDictionary_DeliveriesPerReceiver_CountsCorrectly()
    {

        var deliveriesPerReceiver = CountPerReveiver();

        Assert.Equal(3, deliveriesPerReceiver.Count);

        Assert.Equal(4, deliveriesPerReceiver[SmsService]);

    }

    [Fact]
    public void ToDictionary_ById_FindsDeliveryQuickly()
    {

        var deliveryDicTionary = _deliveries
            .ToDictionary(d => d.Id);

        Assert.Equal(DeliveryStatus.DeadLettered, deliveryDicTionary[_deliveries[7].Id].Status);

    }

    [Fact]
    public void ToDictionary_DuplicateKeys_Throws()
    {

        Assert.Throws<ArgumentException>(() => _deliveries.ToDictionary(d => d.SubscriptionId));


        var deliveriesPerReceiver = CountPerReveiver();

        var unknownReceiver = Guid.NewGuid();
        var found = deliveriesPerReceiver.TryGetValue(unknownReceiver, out var count);
        Assert.False(found);

    }

    [Fact]
    public void First_Failed_ReturnsFirstFailedDelivery()
    {
        var firstFailedDelivery = _deliveries.First(d => d.Status == DeliveryStatus.Failed);

        Assert.Same(_deliveries[4], firstFailedDelivery);
    }

    [Fact]
    public void First_NoMatch_Throws()
    {

        Assert.Throws<InvalidOperationException>(() => _deliveries.First(d => d.AttemptCount > 8));
    }


    [Fact]
    public void FirstOrDefault_NoMatch_ReturnsNull()
    {
        var noMatchDelivery = _deliveries.FirstOrDefault(d => d.AttemptCount > Delivery.MaxAttempts);

        Assert.Null(noMatchDelivery);
    }

    [Fact]
    public void Single_SeveralMatches_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => _deliveries.Single(d => d.Status == DeliveryStatus.Failed));
    }

    [Fact]
    public void Single_ExactlyOneMatch_ReturnsIt()
    {
        var deadLetteredDelivery = _deliveries.Single(d => d.Status == DeliveryStatus.DeadLettered);

        Assert.Same(_deliveries[7], deadLetteredDelivery);
    }

    [Fact]
    public void Deferred_QueryDoesNotRunUntilUsed()
    {
        var checks = 0;

        var failed = _deliveries.Where(d =>
        {
            checks++;
            return d.Status == DeliveryStatus.Failed;
        });
        Assert.Equal(0, checks);
        var failedList = failed.ToList();
        Assert.Equal(10, checks);

    }

    [Fact]
    public void Deferred_QueryRunsAgainEachTime()
    {
        var checks = 0;

        var failed = _deliveries.Where(d =>
        {
            checks++;
            return d.Status == DeliveryStatus.Failed;
        });
        failed.Count();
        failed.Count();
        Assert.Equal(20, checks);
    }

    [Fact]
    public void Deferred_SeesItemsAddedLater()
    {

        var failed = _deliveries.Where(d => d.Status == DeliveryStatus.Failed);
        var snapshot = failed.ToList();
        _deliveries.Add(Failed(MobileApp, times: 1));
        Assert.Equal(3, snapshot.Count);
        Assert.Equal(4, failed.Count());
    }




    private static Delivery Pending(Guid SubscriptionId)
    {
        return new Delivery { SubscriptionId = SubscriptionId, EventId = Guid.NewGuid() };
    }


    private static Delivery Succeeded(Guid SubscriptionId)
    {
        var delivery = Pending(SubscriptionId);
        delivery.MarkSucceeded();
        return delivery;
    }

    private static Delivery Failed(Guid SubscriptionId, int times)
    {
        var delivery = Pending(SubscriptionId);
        for (var i = 0; i < times; i++)
        {
            delivery.MarkFailed("Reciever returned 500");
        }
        return delivery;

    }

    private static Delivery DeadLettered(Guid subscriptionId)
    {
        return Failed(subscriptionId, Delivery.MaxAttempts);
    }

    private Dictionary<Guid, int> CountPerReveiver()
    {
        return _deliveries
            .GroupBy(d => d.SubscriptionId)
            .ToDictionary(g => g.Key, g => g.Count());
    }


}