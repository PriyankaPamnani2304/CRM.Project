<template>
  <section class="page-wrapper">
    <div class="page-container">

      <!-- Same title style as Customer Detail -->
      <h2 class="page-title">Contact Details</h2>

      <div v-if="contact" class="page-card">

        <!-- Contact Info -->
        <div class="section">
          <h3>Contact Info</h3>

          <div class="details-grid">
            <div><strong>Name:</strong> {{ contact.name }}</div>

            <div><strong>Email:</strong> {{ contact.email }}</div>

            <div><strong>Phone:</strong> {{ contact.phone || "-" }}</div>

            <div><strong>Position:</strong> {{ contact.position || "-" }}</div>

            <div>
              <strong>CreatedDate:</strong>
              {{ formatDate(contact.createdDate) }}
            </div>
          </div>
        </div>

        <!-- Customer Info -->
        <div class="section">
          <h3>Customer Info</h3>

          <div class="details-grid">

            <div>
              <strong>Customer:</strong>

              <router-link
                :to="`/customerdetails/${contact.customerId}`"
                class="customer-link"
              >
                {{ contact.customerName }}
              </router-link>
            </div>

            <div>
              <strong>Status:</strong>

              <span
                :class="{
                  'status-active': contact.customerStatus === 'Active',
                  'status-inactive': contact.customerStatus === 'Inactive'
                }"
              >
                {{ contact.customerStatus }}
              </span>
            </div>

          </div>
        </div>

        <!-- Actions -->
        <div class="detail-actions">

          <button
            v-if="isAdmin || isSalesRep"
            class="btn btn-outline"
             @click="goToEdit(contact.id)"
          >
            Edit
          </button>

          <button
            class="btn btn-secondary"
            @click="$router.back()"
          >
            Back
          </button>

        </div>

      </div>

      <div v-else class="empty-state">
        Contact not found or access denied.
      </div>

    </div>
  </section>
</template>
<script>
import api from "@/services/api";

export default {
  name: "ContactDetailsView",
  data() {
    return {
      contact: null,
    };
  },

  mounted() {
    this.fetchContact();
  },
  computed: {
  isAdmin() {
    return this.$store.state.user?.role === "Admin";
  },
  isSalesRep() {
    return this.$store.state.user?.role === "SalesRep";
  }
},

  methods: {
    async fetchContact() {
      try {
        const response = await api.get(`/contact/${this.$route.params.id}`);

        this.contact = response.data;
      } catch (err) {
        if (!err.response) {
         this.$toast.error("Server is unreachable!");
          return;
        }

        const status = err.response.status;
        const message = err.response.data?.message;

        if (status === 404) {
           this.$toast.error(message || " Not Found !");
          this.$router.push("/contactlist");
        } else if (status === 403) {
          this.$toast.error(message || " You are not allowed !");
          this.$router.push("/contactlist");
        } else if (status === 401) {
          this.$toast.error("Sesson expired Please login again!");
          this.$router.push("/login");
        } else {
          this.$toast.error("An unexpected error occcured!");
        }
      }
    },

    formatDate(date) {
      return new Date(date).toLocaleDateString();
    },
    goToEdit(id){
      this.$router.push(`/updatecontact/${id}`)
    }
  },
};
</script>
<style scoped>
.customer-link{
  color:#2563eb;
  text-decoration:none;
  font-weight:500;
}

.customer-link:hover{
  text-decoration:underline;
}

.status-active{
  color:#2e7d32;
  font-weight:600;
}

.status-inactive{
  color:#d32f2f;
  font-weight:600;
}

.detail-actions{
  margin-top:20px;
  display:flex;
  gap:10px;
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
