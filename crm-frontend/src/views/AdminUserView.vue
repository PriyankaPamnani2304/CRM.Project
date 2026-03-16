<template>
  <div class="customer-page">
    <!-- PAGE HEADER -->
    <div class="page-header">
      <h2 class="page-title">Manage Users</h2>
    </div>

    <!-- ERROR -->
    <div v-if="error" class="empty-state">
      {{ error }}
    </div>

    <!-- TABLE -->
    <div v-else class="table-wrapper">
      <table class="customer-table">
        <thead>
          <tr>
            <th>Name</th>
            <th>Email</th>
            <th>Current Role</th>
            <th>Select New Role</th>
            <th>Action</th>
          </tr>
        </thead>

        <tbody>
          <tr v-for="user in users" :key="user.id">
            <td>{{ user.name }}</td>
            <td>{{ user.email }}</td>
            <td>{{ user.role }}</td>

            <td>
              <select v-model="user.newRole" :disabled="user.role === 'Admin'">
                <option value="" disabled>Select Role</option>
                <option value="Admin">Admin</option>
                <option value="SalesRep">SalesRep</option>
                <option value="Viewer">Viewer</option>
              </select>
            </td>

            <td>
              <button
                class="btn btn-primary btn-sm"
                @click="updateRole(user)"
                :disabled="!user.newRole"
              >
                Update
              </button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>
<script>
import api from "@/services/api";

export default {
  name: "AdminUserView",

  data() {
    return {
      users: [],
      error: "",
      notification: null,
    };
  },

  mounted() {
    this.fetchUsers();
  },

  methods: {
    async fetchUsers() {
      try {
        const response = await api.get("/auth/users");

        this.users = response.data.map((user) => ({
          ...user,
          newRole: "",
        }));
      } catch (err) {
        this.error = err.response?.data || "Failed to load users";
      }
    },

    async updateRole(user) {
      console.log("Token being sent:", localStorage.getItem("token"));
      if (!user.newRole) {
        this.$toast.error("Please Select a role!");
        return;
      }
      if (user.newRole === user.role) {
        this.$toast.info("No changes detected. Please select a different role.");
        return;
      }

      try {
        const response = await api.put(
          `/auth/updaterole/${user.id}?role=${user.newRole}`,
          {},
        );

        this.$toast.success(response.data.message);

        user.role = user.newRole;
        user.newRole = "";
      } catch (err) {
        this.$toast.error(err.response?.data?.message || "Error updating role");
      }
    },
  },
};
</script>
<style scoped lang="scss">
.customer-page {
  padding: 20px;
  background: #eef2f7;
}

/* HEADER */
.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.page-title {
  margin: 0;
}

/* EMPTY STATE */
.empty-state {
  text-align: center;
  margin-top: 30px;
  color: #6b7280;
}

/* TABLE CARD */
.table-wrapper {
  background: white;
  padding: 15px;
  border-radius: 8px;
  border: 1px solid #e5e7eb;
  overflow-x: auto;
}

/* TABLE */
.customer-table {
  width: 100%;
  border-collapse: collapse;
  min-width: 700px;
}

/* HEADER */
.customer-table th {
  background: #f4f6f8;
  padding: 10px;
  text-align: left;
  font-weight: 600;
}

/* CELLS */
.customer-table td {
  padding: 10px;
  border-top: 1px solid #e5e7eb;
  vertical-align: middle;
}

/* ROW HOVER */
.customer-table tr:hover {
  background: #f3f4f6;
  transition: background 0.2s ease;
}

/* SELECT */
.customer-table select {
  padding: 6px 10px;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  background: #f9fafb;
}
</style>
