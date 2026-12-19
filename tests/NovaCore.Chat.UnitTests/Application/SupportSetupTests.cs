using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Chat.Application.Abstractions.Persistence.Configuration;
using NovaCore.Chat.Application.Common.Queues;
using NovaCore.Chat.Application.Features.Setup.Commands.CreateQueue;
using NovaCore.Chat.Domain.Queues;
using NovaCore.Chat.Domain.Queues.ValueObjects;

namespace NovaCore.Chat.UnitTests.Application;

public class SupportSetupTests
{
    private readonly ISupportSetupReadService _reads = Substitute.For<ISupportSetupReadService>();
    private readonly ISupportSetupWriteService _writes = Substitute.For<ISupportSetupWriteService>();

    [Fact]
    public async Task A_taken_queue_code_is_a_conflict()
    {
        GivenQueues(CreateQueue("sales"));
        var handler = new CreateQueueHandler(_reads, _writes);
        var command = new CreateQueueCommand(
            "Sales",
            "Sales",
            Description: null,
            SortOrder: 1);

        await Should.ThrowAsync<ConflictException>(() => handler.Handle(command));

        await _writes
            .DidNotReceive()
            .AddQueueAsync(
                Arg.Any<SupportQueue>(),
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task The_first_queue_becomes_the_default()
    {
        GivenQueues();
        var provisioner = new SupportQueueProvisioner(_reads, _writes);

        await provisioner.EnsureDefaultAsync();

        await _writes
            .Received(1)
            .AddQueueAsync(
                Arg.Any<SupportQueue>(),
                Arg.Any<CancellationToken>());
        await _writes
            .Received(1)
            .MakeDefaultQueueAsync(
                Arg.Any<Guid>(),
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Existing_queues_are_left_alone()
    {
        GivenQueues(CreateQueue("sales"));
        var provisioner = new SupportQueueProvisioner(_reads, _writes);

        await provisioner.EnsureDefaultAsync();

        await _writes
            .DidNotReceive()
            .AddQueueAsync(
                Arg.Any<SupportQueue>(),
                Arg.Any<CancellationToken>());
    }

    private void GivenQueues(params SupportQueue[] queues)
        => _reads.ListQueuesAsync(Arg.Any<CancellationToken>()).Returns(queues);

    private static SupportQueue CreateQueue(string code)
        => SupportQueue.Create(
            QueueCode.Create(code),
            code,
            description: null);
}
