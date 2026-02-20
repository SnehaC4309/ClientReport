//using ClientReport.Models;
//using HotChocolate.Language;
//using HotChocolate.Resolvers;

//namespace ClientReport
//{
//    public class Mutation
//    {




//        public async Task<ClientDetails> UpdateClient(
//            int id,
//            ClientDetails input,
//            IResolverContext ctx,                        
//            [Service] IClientReportService service)
//        {
//            ObjectValueNode obj = ctx.ArgumentLiteral<ObjectValueNode>("input");

//            var provided = obj.Fields
//                              .Select(f => f.Name.Value)
//                              .ToHashSet(StringComparer.OrdinalIgnoreCase);

//            var nodeMap = obj.Fields.ToDictionary(
//                f => f.Name.Value,
//                f => f.Value,
//                StringComparer.OrdinalIgnoreCase
//            );

//            return await service.UpdateAsync(id, input, provided, nodeMap);
//        }




      
//        public async Task<bool> DeleteByScoUserId(
//            string scoUserId,
//            [Service] IClientReportService service)
//        {
//            return await service.DeleteByScoUserIdAsync(scoUserId);
//        }

//    }
//}
