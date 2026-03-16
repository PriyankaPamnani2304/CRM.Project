<template>
  <div class="customer-page">
    <div class="page-header">
      <h2 class="page-title">Customers</h2>

      <button
        v-if="isAdmin || isSalesRep"
        class="btn btn-primary"
        @click="$router.push('/createcustomer')"
      >
        + Create Customer
      </button>
    </div>
    <!-- FILTER CARD -->
    <div class="filter-section">
      <div class="filters">
        <input
          v-model="filters.search"
          placeholder="Search by email, company, phone"
        />

        <select v-model="filters.status">
          <option value="">All Status</option>
          <option value="Active">Active</option>
          <option value="Inactive">Inactive</option>
        </select>

        <button class="btn btn-primary" @click="fetchCustomers">Search</button>
      </div>
    </div>

    <!-- EMPTY STATE -->
    <div v-if="customers.length === 0" class="empty-state">
      <h5>No Customers Found</h5>
    </div>

    <!-- TABLE -->
    <div v-else class="table-wrapper">
      <table class="customer-table">
        <thead>
          <tr>
            <th>Customer</th>
            <th>Email</th>
            <th>Phone</th>
            <th>Address</th>
            <th>CreatedBy</th>
            <th>Created Date</th>
            <th>Status</th>
            <th>Actions</th>
          </tr>
        </thead>

        <tbody>
          <tr v-for="customer in customers" :key="customer.id">
            <td>{{ customer.companyName }}</td>
            <td>{{ customer.email }}</td>
            <td>{{ customer.phone }}</td>
            <td>{{ customer.address || "-" }}</td>
            <td>{{ customer.createdBy || "-" }}</td>
            <td>{{ formatDate(customer.createdDate) }}</td>
            <td>
              <span
                :class="{
                  'status-active': customer.status === 'Active',
                  'status-inactive': customer.status === 'Inactive',
                }"
              >
                {{ customer.status }}
              </span>
            </td>
            <td class="action-buttons">
              <button
                class="icon-btn view"
                @click="viewCustomer(customer.id)"
                title="View Customer"
              >
                <i class="bi bi-eye"></i>
              </button>

              <button
                v-if="isAdmin || isSalesRep"
                class="icon-btn edit"
                @click="updateCustomer(customer.id)"
                title="Edit Customer"
              >
                <i class="bi bi-pencil"></i>
              </button>

              <button
                v-if="isAdmin"
                class="icon-btn delete"
                @click="openDeleteModal(customer)"
                title="Delete Customer"
              >
                <i class="bi bi-trash"></i>
              </button>
            </td>
          </tr>
        </tbody>
      </table>
      <div class="pagination" v-if="totalPages > 1">
        <button @click="prevPage" :disabled="page === 1">Previous</button>

        <button
          v-for="p in totalPages"
          :key="p"
          @click="goToPage(p)"
          :class="{ active: page === p }"
        >
          {{ p }}
        </button>

        <button @click="nextPage" :disabled="page === totalPages">Next</button>
      </div>
      <!-- DELETE CONFIRMATION MODAL -->
    </div>
    <div v-if="showDeleteModal" class="modal-overlay">
      <div class="delete-modal">
        <h5><i class="bi bi-trash icon-btn delete"></i> Delete Customer</h5>

        <p>
          Are you sure you want to delete
          <strong>{{ customerToDelete.companyName }}</strong
          >?
        </p>

        <div class="warning-box">
          <p>This action cannot be undone.</p>
          <p class="future-note">
            Contacts, notes, and related data will also be removed.
          </p>
        </div>

        <div class="modal-actions">
          <button class="btn btn-secondary" @click="showDeleteModal = false">
            Cancel
          </button>

          <button class="btn btn-primary" @click="deleteCustomer">
            Delete
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import api from "@/services/api";

export default {
  name: "CustomerListView",
  data() {
    return {
      customers: [],
      filters: {
        search: "",
        status: "",
      },
      totalCount: 0,
      page: 1,
      pageSize: 10,

      showDeleteModal: false,
      customerToDelete: null,
    };
  },
  computed: {
    isAdmin() {
      return this.$store.state.user?.role === "Admin";
    },
    isSalesRep() {
      return this.$store.state.user?.role === "SalesRep";
    },
    totalPages() {
      return Math.ceil(this.totalCount / this.pageSize);
    },
  },

  mounted() {
    this.fetchCustomers();
  },

  methods: {
    viewCustomer(id) {
      this.$router.push(`/customerdetails/${id}`);
    },
    updateCustomer(id) {
      this.$router.push(`/updatecustomer/${id}`);
    },

    async fetchCustomers() {
      try {
        const response = await api.get(
          `/customer/search?status=${this.filters.status}&search=${this.filters.search}&page=${this.page}&pageSize=${this.pageSize}`,
        );

        this.customers = response.data.items;
        this.totalCount = response.data.totalCount;
      } catch (err) {
        if (err.response) {
          const status = err.response.status;
          const message = err.response.data?.message;

          if (status === 403) {
            this.$toast.error(message || "You are not allowed !");
          } else if (status === 401) {
            this.$toast.error("Sesson expired Please login again!");
            this.$router.push("/login");
          } else {
            this.$toast.error("An unexpected error occcured!");
          }
        } else {
          this.$toast.error("Server is unreachable!");
        }
      }
    },
    formatDate(date) {
      return new Date(date).toLocaleDateString();
    },
    openDeleteModal(customer) {
      this.customerToDelete = customer;
      this.showDeleteModal = true;
    },
    async deleteCustomer() {
      try {
        await api.delete(`/customer/${this.customerToDelete.id}`);

        this.$toast.success("Customer deleted successfully");

        // Close modal and reset
        this.showDeleteModal = false;
        this.customerToDelete = null;

        // Refresh the customer list
        this.fetchCustomers();
      } catch (err) {
        if (!err.response) {
          this.$toast.error("Server is unreachable!");
          return;
        }

        const status = err.response.status;
        const message = err.response.data?.message;

        if (status === 404) {
          this.$toast.error(message || "Customer Not Found !");
          this.$router.push("/customerlist");
        } else if (status === 403) {
          this.$toast.error(message || "You are not allowed !");
          this.$router.push("/customerlist");
        } else if (status === 401) {
          this.$toast.error("Sesson expired Please login again!");
          this.$router.push("/login");
        } else {
          this.$toast.error("An unexpected error occcured!");
        }
      }
    },
    nextPage() {
      if (this.page < this.totalPages) {
        this.page++;
        this.fetchCustomers();
      }
    },

    prevPage() {
      if (this.page > 1) {
        this.page--;
        this.fetchCustomers();
      }
    },

    goToPage(p) {
      this.page = p;
      this.fetchCustomers();
    },
  },
};
</script>
<style scoped lang="scss">
@use "../assets/scss/variable" as var;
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

/* CREATE BUTTON */

/* FILTER CARD */
.filter-section {
  background: white;
  padding: 16px;
  border-radius: 8px;
  margin-bottom: 20px;
  border: 1px solid #e5e7eb;
}

/* FILTER FLEX */
.filters {
  display: flex;
  gap: 10px;
  flex-wrap: wrap;
}

/* INPUTS */
.filters input,
.filters select {
  padding: 8px 10px;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  background: #f9fafb;
}

/* SEARCH BUTTON */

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
  min-width: 900px;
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
}

/* ROW HOVER */
.customer-table tr:hover {
  background: #f9fafb;
}

/* ACTION BUTTONS */
.action-buttons {
  display: flex;
  gap: 8px;
}

/* ICON BUTTON */
.icon-btn {
  border: none;
  width: 34px;
  height: 34px;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 6px;
  cursor: pointer;
  font-size: 15px;
  transition: background 0.2s;
}

/* VIEW */
.icon-btn.view {
  background: #e8f5e9;
  color: #2e7d32;
}

.icon-btn.view:hover {
  background: #c8e6c9;
}

/* EDIT */
.icon-btn.edit {
  background: #fff3e0;
  color: #ef6c00;
}

.icon-btn.edit:hover {
  background: #ffe0b2;
}

/* DELETE */
.icon-btn.delete {
  background: #ffebee;
  color: #c62828;
}

.icon-btn.delete:hover {
  background: #ffcdd2;
}

.filters input,
.filters select {
  border: 1px solid var.$primary; /* matches navbar blue */
  border-radius: var.$btn-border-radius;
  padding: 0.45rem 0.75rem;
  font-family: var.$font-family-base;
  transition: all 0.2s ease;

  &:focus {
    border-color: darken(var.$primary, 5%);
    box-shadow: 0 0 0 0.15rem rgba(59, 130, 246, 0.15);
    outline: none;
  }
}
.modal-overlay {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background: rgba(0, 0, 0, 0.35); /* semi-transparent dark */
  display: flex;
  justify-content: center;
  align-items: center;
  z-index: 2000; /* on top of everything */
}

/* MODAL CARD */
.delete-modal {
  background: #fff;
  padding: 2rem;
  width: 420px;
  max-width: 90%; /* responsive for mobile */
  border-radius: 12px;
  border: 1px solid #e5e7eb;
  box-shadow: 0 10px 30px rgba(0, 0, 0, 0.15);
  position: relative;
  text-align: left;
  font-family: var.$font-family-base;
}

/* MODAL TITLE */
.delete-modal h5 {
  font-size: 1.25rem;
  font-weight: 600;
  display: flex;
  align-items: center;
  gap: 0.5rem;
  margin-bottom: 1rem;
}

/* WARNING BOX */
.warning-box {
  background: #fff5f5;
  border: 1px solid #fecaca;
  padding: 12px;
  border-radius: 6px;
  margin: 15px 0;
  font-size: 0.9rem;
  color: #b91c1c;
}

/* FUTURE NOTE */
.future-note {
  color: #6b7280;
  font-size: 0.85rem;
  margin-top: 4px;
}

/* MODAL ACTION BUTTONS */
.modal-actions {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
}
@media (max-width: 480px) {
  .delete-modal {
    width: 90%;
    padding: 1.5rem;
  }
  .modal-actions {
    flex-direction: column-reverse;
    gap: 8px;
  }
  .btn-delete,
  .btn-cancel {
    width: 100%;
  }
}
.btn-delete {
  background: #dc2626;
}

.btn-delete:hover {
  background: #b91c1c;
}
.status-active {
  color: #2e7d32; /* green */
  font-weight: 600;
}

.status-inactive {
  color: #d32f2f; /* red */
  font-weight: 600;
}
.status-active,
.status-inactive {
  font-size: 0.85rem; /* slightly smaller than table text */
  font-weight: 600;
  line-height: 1.2;
}

.status-active {
  color: #2e7d32; /* green, same as other pages */
}

.status-inactive {
  color: #d32f2f; /* red, same as other pages */
}
.customer-table tr:hover {
  background: #f3f4f6; /* slightly darker than default row background */
  transition: background 0.2s ease;
}
.customer-table td {
  padding: 8px 10px; /* slightly smaller for neatness */
  vertical-align: middle; /* aligns all cell content vertically */
}

.status-active,
.status-inactive {
  display: inline-block; /* keeps text inline */
  vertical-align: middle;
  font-size: 0.85rem; /* smaller than table text */
  font-weight: 600;
}
.status-active {
  color: #2e7d32;
  font-weight: 600;
  font-size: 0.85rem;
}
.status-inactive {
  color: #d32f2f;
  font-weight: 600;
  font-size: 0.85rem;
}
.status-active,
.status-inactive {
  display: inline-flex; /* align dot and text horizontally */
  align-items: center; /* vertically center dot with text */
  gap: 4px; /* space between dot and text */
  font-weight: 600;
  font-size: 0.85rem;
}

/* Dot before text */
.status-active::before,
.status-inactive::before {
  content: "";
  width: 6px;
  height: 6px;
  border-radius: 50%;
  display: inline-block;
}

/* Dot colors */
.status-active::before {
  background-color: #2e7d32; /* green */
}

.status-inactive::before {
  background-color: #d32f2f; /* red */
}
.pagination {
  margin-top: 15px;
  display: flex;
  gap: 6px;
  justify-content: center;
}

.pagination button {
  padding: 6px 10px;
  border: 1px solid #d1d5db;
  background: white;
  cursor: pointer;
}

.pagination button.active {
  background: #3b82f6;
  color: white;
}
</style>
