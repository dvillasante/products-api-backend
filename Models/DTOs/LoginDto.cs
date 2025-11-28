using System;
using System.Collections.Generic;
using System.Text;

namespace Models.DTOs;

public record LoginDto(string Email, string Password);
