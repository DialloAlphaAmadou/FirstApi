using FirstApi.Repository;
using FirstApi.Models;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace FirstApi.Services
{
    public class UserService : IService<User>
    {
        private readonly IRepository<User> _repository;

        public UserService(IRepository<User> repository) => _repository = repository;

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            try
            {
                return await _repository.GetAllAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de la r�cup�ration des utilisateurs.", ex );
            }
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            try
            {
                var user = await _repository.GetByIdAsync(id);
                if (user == null)
                    throw new KeyNotFoundException($"Utilisateur avec ID {id} introuvable.");
                return user;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de la r�cup�ration des utilisateurs.", ex);
            }
        }

        public async Task AddAsync(User user)
        {
            bool existing = await _repository.ExistsAsync(u => u.Email == user.Email, true);
            if (existing)
                throw new InvalidOperationException("Cet Email existe déjà.");

            try
            {
                await _repository.AddAsync(user);
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("Erreur base de donn�es lors de l'ajout de l'utilisateur", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de l'ajout de l'utilisateur.", ex);
            }
        }

        public async Task UpdateAsync(User user)
        {
            try
            {
                var existingUser = await this.GetByIdAsync(user.Id);

                existingUser!.Name = user.Name;
                existingUser.FirstName = user.FirstName;
                existingUser.Email = user.Email;
                existingUser.Phone = user.Phone;

                await _repository.UpdateAsync(existingUser);
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("Erreur base de donn�es lors de la mise � jour de l'utilisateur", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de la mise � jour de l'utilisateur.", ex);
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var user = await this.GetByIdAsync(id);
                user!.IsActive = false;
                await _repository.UpdateAsync(user); 
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("Erreur base de donn�es lors de la suppression de l'utilisateur", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de la suppression de l'utilisateur.", ex);
            }
        }

        public async Task<User?> GetByConditionAsync(Expression<Func<User, bool>> predicate, bool ignoreFilters = false)
        {
            try
            {
                var user = await _repository.GetByConditionAsync(predicate);
                if (user == null)
                    throw new KeyNotFoundException($"Utilisateur introuvable.");
                return user;
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de la r�cup�ration de l'utilisateur par email.", ex);
            }
        }

        public async Task<bool> ExistsAsync(Expression<Func<User, bool>> predicate, bool ignoreFilters = false)
        {
            try
            {
                return await _repository.ExistsAsync(predicate, ignoreFilters);
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de la r�cup�ration de l'utilisateur par email.", ex);
            }
        }

    }
}