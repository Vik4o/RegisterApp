using System;
using System.Collections.Generic;
using System.Text;

namespace RegisterSystem;

public static class RegisterEventHelpers
{
    public static bool CheckAllFieldsRegister(string txtUsername, string txtPassword, string txtConfirmPassword)
    {
        return string.IsNullOrWhiteSpace(txtUsername) ||
               string.IsNullOrWhiteSpace(txtPassword) ||
               string.IsNullOrWhiteSpace(txtConfirmPassword);
    }

    public static bool CheckAllFieldsLogin(string txtUsername, string txtPassword)
    {
        return string.IsNullOrWhiteSpace(txtUsername) ||
               string.IsNullOrWhiteSpace(txtPassword);
    }
}
