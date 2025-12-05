using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using KitapPazari2.Models;

namespace KitapPazari2.Security
{
    public class UserRoleProvider : RoleProvider
    {
        public override string ApplicationName { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public override void AddUsersToRoles(string[] usernames, string[] roleNames)
        {
            throw new NotImplementedException();
        }

        public override void CreateRole(string roleName)
        {
            throw new NotImplementedException();
        }

        public override bool DeleteRole(string roleName, bool throwOnPopulatedRole)
        {
            throw new NotImplementedException();
        }

        public override string[] FindUsersInRole(string roleName, string usernameToMatch)
        {
            throw new NotImplementedException();
        }

        public override string[] GetAllRoles()
        {
            throw new NotImplementedException();
        }

        public override string[] GetRolesForUser(string username)
        {
            KITAPPAZARIEntities kp = new KITAPPAZARIEntities();
            KULLANICI k = kp.KULLANICIs.FirstOrDefault(x => x.kKullaniciAdi == username);
            if (k == null)
            {
                return new string[] { };
            }
            string[] roller = new string[k.rol.Length];
            char[] tmp = k.rol.ToCharArray();
            for (int i = 0; i < roller.Length; i++)
            {
                roller[i] = tmp[i].ToString();
            }
            return roller;
        }

        public override string[] GetUsersInRole(string roleName)
        {
            throw new NotImplementedException();
        }

        public override bool IsUserInRole(string username, string roleName)
        {
            throw new NotImplementedException();
        }

        public override void RemoveUsersFromRoles(string[] usernames, string[] roleNames)
        {
            throw new NotImplementedException();
        }

        public override bool RoleExists(string roleName)
        {
            throw new NotImplementedException();
        }
    }
}
