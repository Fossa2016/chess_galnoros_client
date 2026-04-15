using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public static class AdditionalFuncties
{

    // Вспомогательная обёртка. Игнорируем все отмены/ошибки для указанной задачи, Task t не выбросит исключений наружу, никаких
    public static async Task SafeIgnoreErrors(Task t)
    {
        try
        {
            await t;
        }
        catch
        {
            // подавляем любое исключение (ошибка или отмена)
        }
    }
    public static async Task SafeIgnoreCancelations(Task t)
    {
        try
        {
            await t;
        }
        catch (OperationCanceledException)
        {
            // подавляем любое исключение (ошибка или отмена)
        }
    }
}
