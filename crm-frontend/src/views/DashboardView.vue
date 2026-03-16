<template>
  <div class="dashboard-wrapper container py-5">
    <!-- <h2 class="text-center mb-4">Dashboard</h2> -->

    <!-- Loading state -->
    <p v-if="loading" class="text-center">Loading dashboard data...</p>

    <!-- Error state -->
    <p v-if="error" class="text-danger text-center">{{ error }}</p>

    <!-- Dashboard content -->
    <div v-else>
      <div class="stats-grid mb-5">
        <div
          v-for="(value, key) in stats"
          :key="key"
          class="card stat-card"
          :class="{
            'border-danger': key === 'Overdue Reminders',
            'border-warning': key === 'Upcoming Reminders',
            'border-default':
              key !== 'Overdue Reminders' && key !== 'Upcoming Reminders',
          }"
        >
          <h5>{{ key }}</h5>
          <p>{{ value }}</p>
        </div>
      </div>

      <h3 class="mb-3">Recent Notes</h3>

      <!-- Notes list -->
      <ul
        v-if="dashboard.recentNotesCount && dashboard.recentNotesCount.length"
        class="list-group mb-4"
      >
        <li
          v-for="note in dashboard.recentNotesCount"
          :key="note.id"
          class="list-group-item note-item"
        >
          <p class="note-text">
            {{ note.content }}
          </p>

          <div class="note-footer">
            <span v-if="isOverdue(note)" class="badge bg-danger">
              Overdue
            </span>

            <span
              v-else-if="isUpcoming(note)"
              class="badge bg-warning text-dark"
            >
              Upcoming
            </span>

            <span v-else-if="note.reminderDate" class="badge bg-primary  text-dark">
              Reminder
            </span>

            <span class="badge bg-secondary">
              {{ formatDate(note.reminderDate || note.createdDate) }}
            </span>
          </div>
        </li>
      </ul>

      <!-- Empty state -->
      <div v-else class="empty-notes card text-center p-4 mb-4">
        <p class="text-muted mb-1">No notes yet</p>
        <small class="text-muted">
          Notes will appear here when you add reminders for customers.
        </small>
      </div>
      <!-- Admin controls -->
      <div v-if="isAdmin" class="admin-controls card p-3">
        <h4>Admin Controls</h4>
        <p>Here you can update user roles and manage users.</p>
        <button class="btn btn-primary" @click="goToAdmin">Manage Users</button>
      </div>
    </div>
  </div>
</template>
<script>
import api from "@/services/api";

export default {
  name: "DashboardView",

  data() {
    return {
      dashboard: {},
      loading: true,
      error: "",
    };
  },
  mounted() {
    if (sessionStorage.getItem("justLoggedIn")) {
      this.$toast.success(`Welcome Back, ${this.$store.state?.user.name}!`);

      sessionStorage.removeItem("justLoggedIn");
    }
  },
  computed: {
    isAdmin() {
      return this.$store.state.user?.role === "Admin";
    },
    stats() {
      return {
        "Total Customers": this.dashboard.totalCustomers || 0,
        "Active Customers": this.dashboard.activeCustomers || 0,
        "Inactive Customers": this.dashboard.inactiveCustomers || 0,
        "Total Contacts": this.dashboard.totalContacts || 0,
        "Overdue Reminders": this.dashboard.overdueReminders || 0,
        "Upcoming Reminders": this.dashboard.upcomingReminders || 0,
      };
    },
  },

  async created() {
    try {
      const response = await api.get("/dashboard");

      this.dashboard = response.data;
      this.loading = false;
    } catch (error) {
      console.error("Dashboard API error:", error);
      this.loading = false;
      this.error = "Failed to load dashboard. Please try again.";
    }
  },
  methods: {
    goToAdmin() {
      this.$router.push("/adminuser");
    },
    formatDate(dateStr) {
      return new Date(dateStr).toLocaleDateString();
    },
    isOverdue(note) {
      if (!note.reminderDate || note.isReminderCompleted) return false;
      return new Date(note.reminderDate) < new Date();
    },

    isUpcoming(note) {
      if (!note.reminderDate || note.isReminderCompleted) return false;

      const now = new Date();
      const next7Days = new Date();
      next7Days.setDate(now.getDate() + 7);

      const reminder = new Date(note.reminderDate);

      return reminder >= now && reminder <= next7Days;
    },
  },
};
</script>
<style scoped lang="scss">
.dashboard-wrapper {
  min-height: 100vh;
  background: linear-gradient(180deg, #eef2f7 0%, #f8fafc 100%);
}
.stats-grid {
  display: grid;
  grid-template-columns: repeat(6, 1fr);
  gap: 16px;
}

.admin-controls {
  background: #f1f3f5;
  border-radius: 8px;
}

ul.list-group li.list-group-item {
  border-radius: 8px;
  margin-bottom: 8px;
  border: 1px solid #e9ecef;
}

.border-danger {
  background: #fff5f5;
  border-left: 5px solid #dc3545 !important;
}

.border-warning {
  background: #fff9e6;
  border-left: 5px solid #ffc107 !important;
}
.stat-card {
  height: 110px;

  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center; /* ⭐ CENTER HORIZONTALLY */

  padding: 1.5rem 1rem; /* ⭐ breathing space */

  background: #ffffff;
  border-radius: 12px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.06);
  transition: all 0.25s ease;
}
.stat-card h5 {
  font-size: 0.75rem;
  font-weight: 500;
  color: #6c757d;
  text-transform: uppercase;
  letter-spacing: 0.6px;

  margin-bottom: 8px; /* ⭐ spacing */
}

.stat-card p {
  font-size: 1.8rem;
  font-weight: 700;
  margin: 0;
}
.stat-card h5,
.stat-card p {
  text-align: center;
  width: auto;
}

.stat-card:hover {
  transform: translateY(-5px);
  box-shadow: 0 8px 18px rgba(0, 0, 0, 0.08);
}
.note-item {
  padding: 14px;
}
.note-text {
  margin-bottom: 10px;
  font-size: 15px;
}
.note-footer {
  display: flex;
  gap: 10px;
  flex-wrap: wrap;
}
.border-default {
  border-left: 5px solid #0d6efd;
  background: #f8fbff;
}
.empty-notes {
  border: 1px dashed #dee2e6;
  background: #fafafa;
  border-radius: 10px;
}

/* Laptop */
@media (max-width: 1200px) {
  .stats-grid {
    grid-template-columns: repeat(3, 1fr);
  }
}

/* Tablet */
@media (max-width: 768px) {
  .stats-grid {
    grid-template-columns: repeat(2, 1fr);
  }
}

/* Mobile */
@media (max-width: 480px) {
  .stats-grid {
    grid-template-columns: 1fr;
  }
}
</style>
