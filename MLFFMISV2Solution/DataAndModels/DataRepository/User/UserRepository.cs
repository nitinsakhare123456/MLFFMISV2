using DataAndModels.DataModels.Inception;
using DataAndModels.DataModels.UnPaired;
using DataAndModels.DataModels.User;
using NeelabhCoreTools.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAndModels.DataRepository.User
{
    public class UserRepository
    {
        public ResultInfo Insert(UserModel model)
        {
            return new DbTools(Info.DbConnection)
            {
                Command = "[master].[sp_user]",
                SQLAction = "insert",
                Parameters = new List<DbParam> {
                new DbParam { Param ="user_id" , Value = model.Id },
                new DbParam { Param ="group_id" , Value = model.GroupId },
                new DbParam { Param ="name" , Value = model.Name },
                new DbParam { Param ="gender" , Value = model.Gender },
                new DbParam { Param ="mobile" , Value = model.Mobile },
                new DbParam { Param ="email" , Value = model.Email },
                new DbParam { Param ="username" , Value = model.Username },
                new DbParam { Param ="password" , Value = model.Password },
            }
            }.ExecuteScalar();
        }

        public ResultInfo Update(UserModel model)
        {
            return new DbTools(Info.DbConnection)
            {
                Command = "[master].[sp_user]",
                SQLAction = "update",
                Parameters = new List<DbParam> {
                new DbParam { Param ="user_id" , Value = model.Id },
                new DbParam { Param ="group_id" , Value = model.GroupId },
                new DbParam { Param ="name" , Value = model.Name },
                new DbParam { Param ="gender" , Value = model.Gender },
                new DbParam { Param ="mobile" , Value = model.Mobile },
                new DbParam { Param ="email" , Value = model.Email },
                new DbParam { Param ="is_active" , Value = model.IsActive },
            }
            }.Execute();
        }


        public ResultInfo Delete(int id)
        {
            return new DbTools(Info.DbConnection)
            {
                Command = "[master].[sp_user]",
                SQLAction = "delete",
                Parameters = new List<DbParam> {
                new DbParam { Param ="user_id" , Value = id },
            }
            }.Execute();
        }

        public UserModel? Get(int id)
        {
            return List(id)?.FirstOrDefault();
        }

        public List<UserModel>? List(int? id = null, int? groupId = null, bool? isActive = null)
        {
            var rInfo = new DbTools(Info.DbConnection)
            {
                Command = "[master].[sp_user]",
                SQLAction = "select",
                Parameters = new List<DbParam> {
                new DbParam { Param = "user_id" , Value = id },
                new DbParam { Param = "group_id" , Value = groupId },
                new DbParam { Param = "is_active" , Value =isActive },
            }
            }.ExecuteTable();

            if (rInfo.HasError) return null;
            if (rInfo.Table == null) return null;

            var list = new List<UserModel>();

            foreach (DataRow row in rInfo.Table.Rows)
            {
                list.Add(new UserModel
                {
                    Id = row["user_id"].ToInt(),
                    GroupId = row["group_id"].ToInt(),
                    GroupName = row["group_nm"].ToString(),
                    Name = row["name"].ToString(),
                    Mobile = row["mobile"].ToString(),
                    Gender = row["gender"].ToString(),
                    Email = row["email"].ToString(),
                    IsActive = row["is_active"].ToBool(),
                    Username = row["login_username"].ToString(),
                    Password = row["login_pass"].ToString(),
                });
            }

            return list;
        }

    }
}
