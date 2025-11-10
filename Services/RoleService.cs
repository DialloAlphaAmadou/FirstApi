using FirstApi.Repository;
using FirstApi.Models;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace FirstApi.Services
{
    public class RoleService : IService<Role>
    {
        private readonly IRepository<Role> _repository;

        public RoleService(IRepository<Role> repository) => _repository = repository;

        public async Task<IEnumerable<Role>> GetAllAsync()
        {
            try
            {
                return await _repository.GetAllAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de la r�cup�ration des utilisateurs.", ex);
            }
        }

        public async Task<Role?> GetByIdAsync(int id)
        {
            try
            {
                var val = await _repository.GetByIdAsync(id);
                if (val == null)
                    throw new KeyNotFoundException($"ID {id} introuvable.");
                return val;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de la r�cup�ration.", ex);
            }
        }

        public async Task AddAsync(Role val)
        {
            //Validation des attributs
            if (string.IsNullOrWhiteSpace(val.RoleName))
                throw new ArgumentException("Role ne peut pas être vide.");

            //Vérification doublon RoleName
            bool roleExists = await ExistsAsync(r => r.RoleName == val.RoleName, true);
            if (roleExists)
                throw new InvalidOperationException("Role existe déjà.");
                    
            try
            {
                await _repository.AddAsync(val);
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("Erreur base de donn�es lors de l'ajout ", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de l'ajout.", ex);
            }
        }

        public async Task UpdateAsync(Role val)
        {   
            // Validation des attributs
            if (string.IsNullOrWhiteSpace(val.RoleName))
                throw new ArgumentException("Role ne peut pas être vide.");

            // Vérification doublon RoleName
            bool roleExists = await ExistsAsync(r => r.RoleName == val.RoleName && r.Id != val.Id, true);
            if (roleExists)
                throw new InvalidOperationException("Role existe déjà.");

            try
            {
                var existing = await GetByIdAsync(val.Id);

                existing!.RoleName = val.RoleName;
                existing.RoleDetail = val.RoleDetail;

                await _repository.UpdateAsync(existing);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("Erreur base de donnees lors de la mise a jour ", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de la mise a jour.", ex);
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var val = await GetByIdAsync(id);
                val!.IsActive = false;
                await _repository.UpdateAsync(val);
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("Erreur base de donn�es lors de la suppression ", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de la suppression.", ex);
            }
        }

        public async Task<Role?> GetByConditionAsync(Expression<Func<Role, bool>> predicate, bool ignoreFilters = false)
        {
            try
            {
                var val = await _repository.GetByConditionAsync(predicate);
                if (val == null)
                    throw new KeyNotFoundException($"Introuvable.");
                return val;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de la recuperation.", ex);
            }
        }

        public async Task<bool> ExistsAsync(Expression<Func<Role, bool>> predicate, bool ignoreFilters = false)
        {
            try
            {
                return await _repository.ExistsAsync(predicate, ignoreFilters);
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de la recuperation de l'utilisateur par email.", ex);
            }
        }

    }
}