using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventroy_system
{
    public enum UserType
    {
        ADMIN,
        SYSTEM_USER
    }

    public enum OrderStatus
    {
        PENDING,
        DONE,
        CANCELLED


    }

    public enum StkMovType
    {
        ADDITION,
        REDUCTION,
        ADJUSTMENT
    }

    public static class OrderStatusResolver
    {
        // Convert string to OrderStatus enum (case-insensitive)
        public static bool TryResolve(string statusString, out OrderStatus status)
        {
            return Enum.TryParse(statusString, true, out status);
        }

        // Convert OrderStatus enum to string
        public static string Resolve(OrderStatus status)
        {
            return status.ToString();
        }
    }
}
