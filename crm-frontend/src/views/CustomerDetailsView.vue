<template>
  <section class="page-wrapper">
    <div class="page-container">
      <h2 class="page-title">Customer Details</h2>

      <div v-if="customer" class="page-card">
        <!-- Customer Info -->
        <div class="section">
          <h3>Customer Info</h3>
          <div class="details-grid">
            <div><strong>Company:</strong> {{ customer.companyName }}</div>
            <div><strong>Email:</strong> {{ customer.email }}</div>
            <div><strong>Phone:</strong> {{ customer.phone }}</div>
            <div><strong>Address:</strong> {{ customer.address || "-" }}</div>
            <div>
              <strong>CreatedBy:</strong> {{ customer.createdBy || "-" }}
            </div>
            <div>
              <strong>Status:</strong>
              <span
                :class="{
                  'status-active': customer.status === 'Active',
                  'status-inactive': customer.status === 'Inactive',
                }"
              >
                {{ customer.status }}
              </span>
            </div>
            <div>
              <strong>Created Date:</strong>
              {{ formatDate(customer.createdDate) }}
            </div>
          </div>
        </div>

        <!-- Contacts -->
        <div class="section">
          <h3>Contacts</h3>
          <div v-if="loadingContacts" class="loading">Loading contacts...</div>
          <div v-else-if="contacts.length === 0" class="empty">
            No contacts found.
          </div>
          <table v-else class="page-table">
            <thead>
              <tr>
                <th>Name</th>
                <th>Email</th>
                <th>Phone</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="c in contacts" :key="c.id">
                <td>{{ c.name }}</td>
                <td>{{ c.email }}</td>
                <td>{{ c.phone }}</td>
              </tr>
            </tbody>
          </table>
          <router-link :to="`/contactlist`" class="btn-manage btn-primary"
            >Manage Contacts</router-link
          >
        </div>

        <!-- Notes -->
        <div class="section">
          <h3>Notes</h3>
          <div v-if="loadingNotes" class="loading">Loading notes...</div>
          <div v-else-if="notes.length === 0" class="empty">
            No notes found.
          </div>
          <table v-else class="page-table">
            <thead>
              <tr>
                <th>Note</th>
                <th>Date</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="n in notes" :key="n.id">
                <td>{{ n.content }}</td>
                <td>{{ formatDate(n.createdDate) }}</td>
              </tr>
            </tbody>
          </table>
          <router-link :to="`/notelist`" class="btn-manage btn-primary"
            >Manage Notes</router-link
          >
        </div>

        <!-- Back Button -->
        <div class="button-center">
          <button class="btn btn-secondary" @click="$router.back()">
            Back
          </button>
        </div>
      </div>

      <!-- Not Found -->
      <div v-else class="empty-state">Customer not found or access denied.</div>
    </div>
  </section>
</template>

<script>
import api from "@/services/api";

export default {
  name: "CustomerDetailsView",
  data() {
    return {
      customer: null,
      contacts: [],
      notes: [],
      loadingContacts: true,
      loadingNotes: true,
    };
  },
  mounted() {
    this.fetchCustomer();
  },
  methods: {
    async fetchCustomer() {
      try {
        const response = await api.get(`/customer/${this.$route.params.id}`);
        this.customer = response.data;
        this.fetchContacts();
        this.fetchNotes();
      } catch (err) {
        this.handleError(err);
      }
    },
    async fetchContacts() {
      this.loadingContacts = true;
      try {
        const response = await api.get(`/contact/${this.customer.id}/contacts`);
        this.contacts = response.data;
      } catch {
        this.contacts = [];
      } finally {
        this.loadingContacts = false;
      }
    },
    async fetchNotes() {
      this.loadingNotes = true;
      try {
        const response = await api.get(`/note/${this.customer.id}/notes`);
        this.notes = response.data;
      } catch {
        this.notes = [];
      } finally {
        this.loadingNotes = false;
      }
    },
    formatDate(date) {
      return new Date(date).toLocaleDateString();
    },
    handleError(err) {
      if (!err.response) {
        this.$toast.error("Server is unreachable!");
        return;
      }
      const status = err.response.status;
      const message = err.response.data?.message;
      if (status === 404 ) {
        this.$toast.error(message || " Not Found !");
        this.$router.push("/customerlist");
      }else if(status==403){
          this.$toast.error(message || " You are not allowed !");
      }
       else if (status === 401) {
        this.$toast.error("Sesson expired Please login again!");
        this.$router.push("/login");
      } else {
        this.$toast.error("An unexpected error occcured!");
      }
    },
  },
};
</script>

<style scoped>

.btn-manage {
  display: inline-block;
  margin-top: 12px;
  padding: 6px 16px;

  border-radius: 6px;
  text-decoration: none;

  transition: background 0.2s ease;
  
  
  padding: 0.5rem 1rem;
  font-size: 0.9rem;

}

.back-btn {
  border: none;
  padding: 8px 18px;
  border-radius: 6px;
  cursor: pointer;
  transition: background 0.2s ease;
}
.details-grid,
.page-table tbody {
  color: #4b5563;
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
.details-grid div {
  display: flex;
  align-items: center;
  gap: 4px;
  margin-bottom: 12px;
}

.details-grid strong {
  font-weight: 600;
  /* remove min-width */
}
.status-active::before,
.status-inactive::before {
  vertical-align: middle; /* ensures baseline alignment */
  margin-top: 1px;        /* nudge down slightly */
}
</style>
