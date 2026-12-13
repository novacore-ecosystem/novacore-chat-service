namespace NovaCore.Chat.Application.Features.Support.Queries.GetSupportRecord;

public sealed record GetSupportRecordQuery(Guid Id) : IQuery<SupportRecordDto>;
