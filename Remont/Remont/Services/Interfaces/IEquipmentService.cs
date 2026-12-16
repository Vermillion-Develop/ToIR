using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RemontShared.Models;

namespace Remont.Services.Interfaces;

public interface IEquipmentService
{
    Task<List<Role>?> GetAllRolesAsync();//Тестовый метод, чтобы показать суть работы и работоспособность: view -> viewmodel -> interfaces -> api ->  controller
}
