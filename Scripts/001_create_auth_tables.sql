-- ============================================
-- Phase 1.2: Authentication Tables
-- Database: BudgetTrackerDb
-- ============================================

CREATE TABLE IF NOT EXISTS `users` (
    `id` BIGINT NOT NULL AUTO_INCREMENT,
    `full_name` VARCHAR(100) NOT NULL,
    `email` VARCHAR(256) NOT NULL,
    `password_hash` VARCHAR(500) NOT NULL,
    `phone_number` VARCHAR(20) NULL,
    `role` VARCHAR(20) NOT NULL DEFAULT 'User',
    `is_active` TINYINT(1) NOT NULL DEFAULT 1,
    `last_login_at` DATETIME(6) NULL,
    `created_at` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `updated_at` DATETIME(6) NULL,
    `created_by` VARCHAR(256) NULL,
    `updated_by` VARCHAR(256) NULL,
    `is_deleted` TINYINT(1) NOT NULL DEFAULT 0,
    PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE UNIQUE INDEX `ix_users_email` ON `users` (`email`);

-- ============================================

CREATE TABLE IF NOT EXISTS `refresh_tokens` (
    `id` BIGINT NOT NULL AUTO_INCREMENT,
    `token` VARCHAR(500) NOT NULL,
    `user_id` BIGINT NOT NULL,
    `expires_at` DATETIME(6) NOT NULL,
    `revoked_at` DATETIME(6) NULL,
    `created_by_ip` VARCHAR(50) NULL,
    `revoked_by_ip` VARCHAR(50) NULL,
    `replaced_by_token` VARCHAR(500) NULL,
    `created_at` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `updated_at` DATETIME(6) NULL,
    `created_by` VARCHAR(256) NULL,
    `updated_by` VARCHAR(256) NULL,
    `is_deleted` TINYINT(1) NOT NULL DEFAULT 0,
    PRIMARY KEY (`id`),
    CONSTRAINT `fk_refresh_tokens_users_user_id` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE UNIQUE INDEX `ix_refresh_tokens_token` ON `refresh_tokens` (`token`);
CREATE INDEX `ix_refresh_tokens_user_id` ON `refresh_tokens` (`user_id`);
