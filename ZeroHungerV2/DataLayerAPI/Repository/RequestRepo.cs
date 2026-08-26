using DataLayerAPI.EF;
using DataLayerAPI.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataLayerAPI.Repository
{
    public class RequestRepo
    {
        ZeroHungerContext db;
        public RequestRepo(ZeroHungerContext db)
        {
            this.db = db;
        }
        public bool Create(CollectRequest cr)
        {
            db.CollectRequests.Add(cr);
            return db.SaveChanges() >0;
        }

        public List<CollectRequest> Pending()
        {
            return db.CollectRequests.ToList();
        }

        //Update Status In CollectRequest table(Accpet Or reject)
        public bool Accept(int id)
        {
            var exobj = db.CollectRequests.Find(id);
            
            if (exobj.Status == "Pending")
            {
                exobj.Status = "Accpet";
                
            }
            return db.SaveChanges() > 0;
        }
        public bool Reject(int id)
        {
            var exobj=db.CollectRequests.Find(id);
           
            if (exobj.Status == "Pending")
            {
                exobj.Status = "Reject";
            }
         
            return db.SaveChanges() > 0;
        }

        public List<CollectRequest> Get()
        {
           return db.CollectRequests.ToList();
        }

       





        }
}
