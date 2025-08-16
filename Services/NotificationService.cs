using Grpc.Core;
using GrpcServerSample;
using System.Threading.Tasks;

namespace Case.Services
{
    public class NotificationService : NotificationProto.NotificationProtoBase
    {
        public override async Task StreamNotifications(
            EmptyRequest request,
            IServerStreamWriter<NotificationResponse> responseStream,
            ServerCallContext context)
        {
            while (!context.CancellationToken.IsCancellationRequested)
            {
                var response = new NotificationResponse
                {
                    Message = $"Notification at {DateTime.UtcNow:O}"
                };

                await responseStream.WriteAsync(response);
                await Task.Delay(1000, context.CancellationToken);
            }
        }

        public override async Task StreamContentNotifications(
            ContentRequest request,
            IServerStreamWriter<NotificationResponse> responseStream,
            ServerCallContext context)
        {
            int count = 0;
            while (!context.CancellationToken.IsCancellationRequested)
            {
                var response = new NotificationResponse
                {
                    Message = $"{request.Title} notification #{++count} at {DateTime.UtcNow:O}"
                };

                await responseStream.WriteAsync(response);
                await Task.Delay(1500, context.CancellationToken);
            }
        }
    }
}