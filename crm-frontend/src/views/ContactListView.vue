<template>
  <div class="customer-page">
    <div class="page-header">
      <h2 class="page-title">Contacts</h2>

      <button
        v-if="isAdmin || isSalesRep"
        class="btn btn-primary"
        @click="$router.push('/createcontact')"
      >
        + Create Contact
      </button>
    </div>
    <div>
      <div v-if="contacts.length === 0" class="empty-state">
        <h5>No Contacts Found</h5>
      </div>
      <div v-else class="table-wrapper">
        <table class="customer-table">
          <thead>
            <tr>
              <th>Name</th>
              <th>Email</th>
              <th>Phone</th>
              <th>Position</th>
              <th>CreatedDate</th>
              <th>CustomerName</th>
              <th>CustomerStatus</th>
              <th>Actions</th>
            </tr>
          </thead>

          <tbody>
            <tr v-for="contact in contacts" :key="contact.id">
              <td>{{ contact.name }}</td>
              <td>{{ contact.email }}</td>
              <td>{{ contact.phone || "-" }}</td>
              <td>{{ contact.position || "-" }}</td>
              <td>{{ formatDate(contact.createdDate) }}</td>
              <td>{{ contact.customerName }}</td>
              <td>
                <span
                  :class="{
                    'status-active': contact.customerStatus === 'Active',
                    'status-inactive': contact.customerStatus === 'Inactive',
                  }"
                >
                  {{ contact.customerStatus }}
                </span>
              </td>
              <td class="action-buttons">
                <button
                  class="icon-btn view"
                  @click="viewContact(contact.id)"
                  title="View Contact"
                >
                  <i class="bi bi-eye"></i>
                </button>

                <!-- EDIT BUTTON -->
                <button
                  v-if="isAdmin || isSalesRep"
                  class="icon-btn edit"
                  @click="handleEdit(contact)"
                  :title="
                    contact.customerStatus === 'Inactive'
                      ? 'Cannot edit contact for inactive customer'
                      : 'Edit Contact'
                  "
                  :class="{ inactive: contact.customerStatus === 'Inactive' }"
                >
                  <i class="bi bi-pencil"></i>
                </button>

                <!-- DELETE BUTTON (Admin only) -->
                <button
                  v-if="isAdmin"
                  class="icon-btn delete"
                  @click="openDeleteModal(contact)"
                  title="Delete Contact"
                >
                  <i class="bi bi-trash"></i>
                </button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
      <div v-if="showDeleteModal" class="modal-overlay">
      <div class="delete-modal">
        <h5><i class="bi bi-trash icon-btn delete"></i> Delete Contact</h5>

        <p>
          Are you sure you want to delete
          <strong>{{ contactToDelete.name }}</strong
          >?
        </p>

        <div class="warning-box">
          <p>This action cannot be undone.</p>
          <p class="future-note">
            Contacts  and related data will also be removed.
          </p>
        </div>

        <div class="modal-actions">
          <button class="btn btn-secondary" @click="showDeleteModal = false">
            Cancel
          </button>

          <button class="btn btn-primary" @click="deleteContact">
            Delete
          </button>
        </div>
      </div>
    </div>
    </div>
  </div>
</template>
<script>
import api from "@/services/api";

export default {
  name: "ContactListView",
  data() {
    return {
      contacts: [],
      showDeleteModal: false,
      contactToDelete: null,
    };
  },
  mounted() {
    this.fetchContacts();
  },
  computed: {
    isAdmin() {
      return this.$store.state.user?.role === "Admin";
    },
    isSalesRep() {
      return this.$store.state.user?.role === "SalesRep";
    },
  },
  methods: {
    viewContact(id) {
      this.$router.push(`/contactdetails/${id}`);
    },
    updateContact(id) {
      this.$router.push(`/updatecontact/${id}`);
    },
   
    async fetchContacts() {
      try {
        const response = await api.get("/contact");

        this.contacts = response.data;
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
    
      handleEdit(contact) {
        if (contact.customerStatus === "Inactive") {
          this.$toast.info("Cannot edit contact for inactive customer");
          return;
        }
        this.updateContact(contact.id);
      },
       openDeleteModal(contact) {
      this.contactToDelete = contact;
      this.showDeleteModal = true;
    },
    async deleteContact() {
      const id=this.contactToDelete.id
      try {
        await api.delete(`/contact/${id}`);

        this.$toast.success("Contact deleted successfully");

        // Close modal and reset
        this.showDeleteModal = false;
        this.contactToDelete = null;

        // Refresh the customer list
        this.fetchContacts();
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
    },
  }
</script>
<style scoped  lang="scss">
@use "../assets/scss/variable" as var;
/* PAGE */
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

.page-title {
  margin-bottom: 20px;
}

/* EMPTY STATE */


/* TABLE WRAPPER */
.table-wrapper {
  background: white;
  padding: 15px;
  border-radius: 8px;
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
  background-color: #f4f6f8;
  padding: 10px;
  text-align: left;
}

/* CELLS */
.customer-table td {
  padding: 10px;
  border-top: 1px solid #eee;
}

/* ROW HOVER */
.customer-table tr:hover {
  background-color: #f9f9f9;
}

/* BUTTONS */

.view {
  background-color: #4caf50;
}

.edit {
  background-color: #ff9800;
}

.delete {
  background-color: #f44336;
}
.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

/* CREATE BUTTON */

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
.icon-btn.disabled {
  opacity: 0.5;
  cursor: not-allowed;
  pointer-events: none;
}
.customer-table tr:hover {
  background: #f3f4f6; /* slightly darker than default row background */
  transition: background 0.2s ease;
}
.customer-table td {
  padding: 8px 10px; /* slightly smaller for neatness */
  vertical-align: middle; /* aligns all cell content vertically */
}
.disabled-btn {
  opacity: 0.5;
  cursor: not-allowed;
  pointer-events: none; /* prevents clicks */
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
.icon-btn.edit.inactive {
  opacity: 0.6; /* subtle hint it's not active */
  cursor: not-allowed;
}
.status-active,
.status-inactive {
  display: inline-flex;      /* align dot and text horizontally */
  align-items: center;       /* vertically center dot with text */
  gap: 4px;                  /* space between dot and text */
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
</style>
